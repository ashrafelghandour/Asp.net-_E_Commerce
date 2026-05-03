using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CartRepository(AppDbContext _context) : IcartItemRepo
{

    

    public async Task<ShoppingCart?> GetCartByUserIdAsync(int userId)
    {
        var cart = await _context.ShoppingCarts
            .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new ShoppingCart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            await _context.ShoppingCarts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<CartItem> AddToCartAsync(int userId, int productId, int quantity)
    {
       
        var cart = await GetCartByUserIdAsync(userId);
        var product = await _context.Products.FindAsync(productId);

        if (product == null)
            throw new Exception("Product not found");

        var existingItem = cart?.CartItems.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            _context.CartItems.Update(existingItem);
        }
        else
        {
            existingItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = quantity,
                CreatedAt = DateTime.UtcNow
            };
            await _context.CartItems.AddAsync(existingItem);
        }

        await _context.SaveChangesAsync();
        return existingItem;
    }

    public async Task<bool> RemoveFromCartAsync(int userId, int productId)
    {
        var cart = await GetCartByUserIdAsync(userId);
        var item = cart?.CartItems.FirstOrDefault(i => i.ProductId == productId);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    public async Task UpdateQuantityAsync(int userId, int productId, int quantity)
    {
        var cart = await GetCartByUserIdAsync(userId);
        var item = cart!.CartItems.FirstOrDefault(i => i.ProductId == productId);

        if (item != null)
        {
            if (quantity <= 0)
            {
                await RemoveFromCartAsync(userId, productId);
            }
            else
            {
                item.Quantity = quantity;
                _context.CartItems.Update(item);
                await _context.SaveChangesAsync();
            }
        }
    }

    public async Task ClearCartAsync(int userId)
    {
        var cart = await GetCartByUserIdAsync(userId);
        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync();
    }
}