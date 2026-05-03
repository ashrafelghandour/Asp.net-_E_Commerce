using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;
    private readonly ILogger _logger;
    private readonly IEmailService _emailService;

 public AuthController(
     IUserRepository userRepository,
     IConfiguration configuration,
     IMapper mapper,
     ILogger<AuthController> logger,
     IEmailService emailService)
 {
  _userRepository = userRepository;
  _configuration = configuration;
  _mapper = mapper;
  _logger = logger;
  _emailService = emailService;
 }


 /// <summary>
 /// Registers a new user with the provided details. Validates email and username uniqueness, hashes the password, and returns a JWT token along with a refresh token upon successful registration.
 /// </summary>
 /// <param name="request"></param>
 /// <returns> anonyms Class With Action  Result</returns> 
 [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {

           // if Email exists return bad request with message "Email already registered"
           
           var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
            if (existingEmail != null){
                return BadRequest(new 
                {
                    Success = false,
                    Message = "Email already registered"
                });
            }
            //  if username exists return bad request with message "Username already taken"
            var existingUsername = await _userRepository.GetByUsernameAsync(request.Username);
            if (existingUsername != null)
            {
                return BadRequest(new 
                {
                    Success = false,
                    Message = "Username already taken"
                });
            }


            var user = _mapper.Map<User>(request);
            

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            user.Role = "Customer";
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow; 
            user.Username = request.Username;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Phone = request.Phone;


   
            var createdUser = await _userRepository.AddAsync(user);
            var token = GenerateJwtToken(createdUser);
            var refreshToken = GenerateRefreshToken();

            // Save refresh token
            createdUser.RefreshToken = refreshToken;
            createdUser.RefreshTokenExpiryAt = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(createdUser);

            var userDto = _mapper.Map<UserDto>(createdUser);
            await _emailService.SendWelcomeEmailAsync(user.Email.Trim(),user.Username);
            return Ok(new
            {
                Success = true,
                Message = "Registration successful",
                Data = new
                {
                    token,
                    refreshToken,
                    user = userDto
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, new 
            {
                Success = false,
                Message = "An error occurred during registration"
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {


      try
      {

        var user = await _userRepository.GetByEmailAsync(request.Email);

       if(user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
       {
        return Unauthorized(new 
        {
            Success = false,
            Message = "Invalid email or password"
        });

       }

       if(!user.IsActive)
       {
        return Unauthorized(new 
        {
            Success = false,
            Message = "Account is deactivated. Please contact support."
        });
       }

       var token = GenerateJwtToken(user);
       var refreshToken = GenerateRefreshToken();
       // Save refresh token
       user.RefreshToken = refreshToken;
       user.RefreshTokenExpiryAt = DateTime.UtcNow.AddDays(7);
       await _userRepository.UpdateAsync(user);

       var userDto = _mapper.Map<UserDto>(user);

       return Ok(new 
       {
        Success = true,
        Message = "Login successful",
        Data = new 
        {
            token,
            refreshToken,
            user = userDto
        }
       });
      }catch (Exception ex)
      {
       _logger.LogError(ex, "Error during login");
       return StatusCode(500, new
       {
        Success = false,
        Message = "An error occurred during login"
       });
       }   

    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);
            
            if (user == null || user.RefreshTokenExpiryAt <= DateTime.UtcNow)
            {
                return Unauthorized(new 
                {
                    Success = false,
                    Message = "Invalid or expired refresh token"
                });
            }

            var newToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();


            //Update user with new refresh token in database
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryAt = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            return Ok(new 
            {
                Success = true,
                Data = new
                {
                    token = newToken,
                    refreshToken = newRefreshToken
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return StatusCode(500, new 
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value?? "0");
            var user = await _userRepository.GetByIdAsync(userId);

            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiryAt = null;
                await _userRepository.UpdateAsync(user);
            }

            return Ok(new 
            {
                Success = true,
                Message = "Logged out successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return StatusCode(500, new 
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return NotFound(new {

                    Success = false,
                    Message = "User not found"
                });
            }

            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return BadRequest(new 
                {
                    Success = false,
                    Message = "Current password is incorrect"
                });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            
            await _emailService.SendPasswordResetAsync(user.Email,request.NewPassword);
            return Ok(new 
            {
                Success = true,
                Message = "Password changed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password");
            return StatusCode(500, new 
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [Authorize()]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return NotFound(new 
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            var userDto = _mapper.Map<UserDto>(user);
            return Ok(new 
            {
                Success = true,
                Data = userDto
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return StatusCode(500, new 
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]!;
        var issuer = jwtSettings["Issuer"]!;
        var audience = jwtSettings["Audience"]!;
        var expiryMinutes = int.Parse(jwtSettings["ExpirationInMinutes"]!);


        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        { 

            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.GivenName, user.FirstName),
            new Claim(ClaimTypes.Surname, user.LastName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

