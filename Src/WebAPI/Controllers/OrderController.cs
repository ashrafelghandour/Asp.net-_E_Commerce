using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Enums;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Infrastructure.Service;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(IOrderRepo _orderRepository ,
 IcartItemRepo _cartRepository,
IProductRepo _productRepository,
IMapper _mapper,
IEmailService emailService) : ControllerBase
{
 
    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

    private string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetUserId();
        var orders = await _orderRepository.GetOrdersByUserAsync(userId);
        var ordersDto = _mapper.Map<IEnumerable<OrderResponseDto>>(orders);
        return Ok(new { success = true, data = ordersDto });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var userId = GetUserId();
        var order = await _orderRepository.GetOrderWithDetailsAsync(id);

        if (order == null)
            return NotFound(new { success = false, message = "Order not found" });

        if (order.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        var orderDto = _mapper.Map<OrderResponseDto>(order);
        return Ok(new { success = true, data = orderDto });
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto createDto)
    {
        var userId = GetUserId();
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart == null || !cart.CartItems.Any())
            return BadRequest(new { success = false, message = "Cart is empty" });

        foreach (var item in cart.CartItems)
        {
            if (item.Product.StockQuantity < item.Quantity)
                return BadRequest(new { success = false, message = $"Insufficient stock for product: {item.Product.Name}" });
        }

        var subTotal = cart.CartItems.Sum(i => i.Product.Price * i.Quantity);
        var shippingCost = subTotal > 500 ? 0 : 50;
        var tax = subTotal * 0.14m; // 14% VAT
        var totalAmount = subTotal + shippingCost + tax;

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending.ToString(),
            SubTotal = subTotal,
            ShippingCost = shippingCost,
            Tax = tax,
            TotalAmount = totalAmount,
            ShippingAddress = createDto.ShippingAddress,
            BillingAddress = createDto.BillingAddress,
            PaymentMethod = createDto.PaymentMethod,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price,
                CreatedAt = DateTime.UtcNow
            });

             await _productRepository.UpdateStockAsync(item.ProductId, item.Quantity);
        }

        var createdOrder = await _orderRepository.AddAsync(order);
        var email = User.FindFirst(ClaimTypes.Email)?.Value.ToString()??null;
        await emailService.SendOrderConfirmationAsync(email, order.OrderNumber,totalAmount);
        await _cartRepository.ClearCartAsync(userId);
        
        var orderDto = _mapper.Map<OrderResponseDto>(createdOrder);
        return Ok(new { success = true, data = orderDto, message = "Order created successfully" });
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = GetUserId();
        var order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
            return NotFound(new { success = false, message = "Order not found" });

        if (order.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        if (order.Status != "Pending")
            return BadRequest(new { success = false, message = "Only p.Productending orders can be cancelled" });

        order.Status = "Cancelled";
        await _orderRepository.UpdateAsync(order);

        return Ok(new { success = true, message = "Order cancelled successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusDto statusDto)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
            return NotFound(new { success = false, message = "Order not found" });

        order.Status = statusDto.Status;
        await _orderRepository.UpdateAsync(order);

        return Ok(new { success = true, message = "Order status updated successfully" });
    }
}

public class UpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;
}