using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IcartItemRepo _cartRepository;
    private readonly IMapper _mapper;

    public CartController(IcartItemRepo cartRepository, IMapper mapper)
    {
        _cartRepository = cartRepository;
        _mapper = mapper;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);
        var cartDto = _mapper.Map<CartResponseDto>(cart);
        return Ok(new { success = true, data = cartDto });
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(AddToCartDto request)
    {
        var userId = GetUserId();
        var item = await _cartRepository.AddToCartAsync(userId, request.ProductId, request.Quantity);
         var itemDto = _mapper.Map<CartItemDto>(item);
        return Ok(new { success = true, message = "Product added to cart", data = itemDto });
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateCartItem(UpdateCartDto request)
    {
        var userId = GetUserId();
        await _cartRepository.UpdateQuantityAsync(userId, request.ProductId, request.Quantity);
        return Ok(new { success = true, message = "Cart updated successfully" });
    }

    [HttpDelete("remove/{productId}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userId = GetUserId();
        var result = await _cartRepository.RemoveFromCartAsync(userId, productId);
        
        if (!result)
            return NotFound(new { success = false, message = "Product not found in cart" });

        return Ok(new { success = true, message = "Product removed from cart" });
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetUserId();
        await _cartRepository.ClearCartAsync(userId);
        return Ok(new { success = true, message = "Cart cleared successfully" });
    }
}