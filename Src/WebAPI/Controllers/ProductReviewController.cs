using System.Runtime.InteropServices;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductReviewsController : ControllerBase
{
    private readonly IProductReviewRepository _reviewRepository;
    private readonly IOrderRepo _orderRepository;
    private readonly IMapper _mapper;

    public ProductReviewsController(
        IProductReviewRepository reviewRepository,
        IOrderRepo orderRepository,
        IMapper mapper)
    {
        _reviewRepository = reviewRepository;
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetProductReviews(int productId)
    {
        var reviews = await _reviewRepository.GetReviewsByProductAsync(productId);
        var averageRating = await _reviewRepository.GetAverageRatingAsync(productId);
        var reviewsDto = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);

        return Ok(new
        {
            success = true,
            data = new
            {
                averageRating,
                totalReviews = reviews.Count(),
                reviews = reviewsDto
            }
        });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateReview(CreateReviewDto createDto)
    {
        var userId = GetUserId();

        var hasReviewed = await _reviewRepository.HasUserReviewedProductAsync(userId, createDto.ProductId);
        if (hasReviewed)
            return BadRequest(new { success = false, message = "You have already reviewed this product" });

        var orders = await _orderRepository.GetOrdersByUserAsync(userId);
        var hasPurchased = orders.Any(o => o.OrderItems.Any(i => i.ProductId == createDto.ProductId) && o.Status == "Delivered");
        if(!hasPurchased)
            return BadRequest(new { success = false, message = "You don't have Order already Delivered to Write Review" });

        var review = new ProductReview
        {
            ProductId = createDto.ProductId,
            UserId = userId,
            Rating = createDto.Rating,
            Comment = (createDto.Comment == "" || createDto.Comment == "string" )? null:createDto.Comment,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var created = await _reviewRepository.AddAsync(review);
        var reviewDto = _mapper.Map<ReviewResponseDto>(created);

        return Ok(new { success = true, data = reviewDto, message = "Review submitted successfully" });
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReview(int id, UpdateReviewDto updateDto)
    {
        var userId = GetUserId();
        var review = await _reviewRepository.GetByIdAsync(id);

        if (review == null)
            return NotFound(new { success = false, message = "Review not found" });

        if (review.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        review.Rating = updateDto.Rating;
        review.Comment = updateDto.Comment;

        await _reviewRepository.UpdateAsync(review);

        return Ok(new { success = true, message = "Review updated successfully" });
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var userId = GetUserId();
        var review = await _reviewRepository.GetByIdAsync(id);

        if (review == null)
            return NotFound(new { success = false, message = "Review not found" });

        if (review.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        review.IsActive = false;
        await _reviewRepository.UpdateAsync(review);

        return Ok(new { success = true, message = "Review deleted successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/response")]
    public async Task<IActionResult> AddAdminResponse(int id, AdminReviewResponseDto responseDto)
    {
        // var review = await _reviewRepository.GetByIdAsync(id);

        // if (review == null)
        //     return NotFound(new { success = false, message = "Review not found" });

        // await _reviewRepository.UpdateAsync(review);

        // return Ok(new { success = true, message = "Response added successfully" });
       return Ok(new { success = false, message = "This Method no't Spurted" });

    }
}