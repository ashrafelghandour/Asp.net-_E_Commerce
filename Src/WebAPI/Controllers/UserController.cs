using System.ComponentModel.DataAnnotations;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace WebAPI.Controllers;  
[ApiController]
[Route("api/[controller]")] 
[Authorize(Roles = "Admin")]
public class UsersController(IUserRepository _UserRepo,ILogger<UsersController> _Logger, IMapper _mapper) :ControllerBase   {
   [HttpGet]
   public async Task<IActionResult> GetAllUsers()
    {
        try
        {
            var users =await _UserRepo.GetAllAsync();

             var usersDto = _mapper.Map<IEnumerable<UserDto>>(users);
            return Ok(new ApiResponse<IEnumerable<UserDto>>(){
                Success = true,
                Data = usersDto
            });
           
        
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        try
        {
            var user = await _UserRepo.GetByIdAsync(id);
            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = $"Not Found User With id {id}",
                 Data = null
             });
            
            var userDto = _mapper.Map<UserDto>(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = userDto
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }

    [HttpGet("{email}")]
    public async Task<IActionResult> GetUserByEmail([EmailAddress]string email)
    {
        try
        {
            var user = await _UserRepo.GetByEmailAsync(email);
            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = $"Not Found User With email {email}",
                 Data = null
             });
            
            var userDto = _mapper.Map<UserDto>(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = userDto
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }

    [HttpGet("{username}")]
    public async Task<IActionResult> GetByUsernameAsync(string username)
    {
        try
        {
            var user = await _UserRepo.GetUsersByRoleAsync(username);
            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = $"Not Found User With username {username}",
                 Data = null
             });
            
            var userDto = _mapper.Map<UserDto>(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = userDto
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }
    [Authorize]
     [HttpGet("{refreshToken}")]
    public async Task<IActionResult> GetByRefreshToken(string RefreshToken)
    {
        try
        {
            var user = await _UserRepo.GetByRefreshTokenAsync(RefreshToken);
            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = $"Not Found User With RefreshToken {RefreshToken}",
                 Data = null
             });
            
            var userDto = _mapper.Map<UserDto>(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = userDto
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }

    [HttpGet("{role}")]
    public async Task<IActionResult> GetUsersByRole(string role)
    {
        try
        {
            var users = await _UserRepo.GetUsersByRoleAsync(role);
            if(users == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = $"Not Found Users With role {role}",
                 Data = null
             });
            
            var userDto = _mapper.Map<IEnumerable<UserDto>>(users);
             return Ok(new ApiResponse<IEnumerable<UserDto>>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = userDto
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }
   
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id,[FromBody]UpdateUserDto userDto)
    {

        try
        {
           
            var user = await _UserRepo.GetByIdAsync(id);

            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = false,
                 Message = $"Not Found User With id {id}",
                 Data = null
             });
            
            _mapper.Map(userDto, user);
            user.UpdatedAt = DateTime.UtcNow;
            await _UserRepo.UpdateAsync(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Get user Successful",
                 Data = _mapper.Map<UserDto>(user)
             });
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult>DeleteUser(int id)
    {
        try
        {
            var user = await _UserRepo.GetByIdAsync(id);

            if(user == null)
                return NotFound(new ApiResponse<UserDto>()
             {
                 Success = false,
                 Message = $"Not Found User With id {id}",
                 Data = null
             });
            
            await _UserRepo.DeleteAsync(user);
             return Ok(new ApiResponse<UserDto>()
             {
                 Success = true,
                 Message = "Delete user Successful",
                 Data = null
             });    
        }catch(Exception ex)
        {
            _Logger.LogInformation(ex.Message);
            return StatusCode(500,new ApiResponse<UserDto>{Message = ex.Message,Success = false});
        }
    }
    
}
