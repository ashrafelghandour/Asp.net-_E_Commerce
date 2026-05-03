using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;

[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepo _productRepository;
    private readonly ICategoryRepo _categoryRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepo      productRepository,
        ICategoryRepo categoryRepository,
        IMapper mapper,
        ILogger<ProductsController> logger)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAllProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var products = await _productRepository.GetAllAsync();
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            
            return Ok(new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Message = "Products retrieved successfully",
                Data = productsDto,
                Pagination = new PaginationInfo
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = products.Count()
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred while retrieving products"
            });
        }
    }

    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedProducts([FromQuery] int count = 8)
    {
        try
        {
            var products = await _productRepository.GetFeaturedProductsAsync(count);
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            
            return Ok(new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Data = productsDto
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting featured products");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }
    [HttpGet("With-Review")]
    public async Task<IActionResult> GetProductsWithReviews()
    {
        try
        {
            var products = await _productRepository.GetProductsWithReviewsAsync();
            if(products == null || !products.Any())
            {
                _logger.LogInformation("No products with reviews found.");
                return Ok(new
                {
                    seccess = true,
                    message = "No products with reviews found."
                });
            }
            var productsDto = _mapper.Map<IEnumerable<ProductWithReviewsDto>>(products);
            return Ok(new
            {
                seccess = true,
                Products = productsDto
            });

        }catch(Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return StatusCode(500, new
            {
                seccess = false,
                message = ex.Message
            });
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Product with ID {id} not found"
                });
            }

            var productDto = _mapper.Map<ProductDto>(product);
            return Ok(new ApiResponse<ProductDto>
            {
                Success = true,
                Data = productDto
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting product {id}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    
    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetProductsByCategory(int categoryId)
    {
        try
        {
            var products = await _productRepository.GetProductsByCategoryIdAsync(categoryId);
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            
            return Ok(new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Data = productsDto
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting products for category {categoryId}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts([FromQuery] string keyword)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Search keyword is required"
                });
            }

            var products = await _productRepository.SearchProductsAsync(keyword);
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            
            return Ok(new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Data = productsDto,
                Message = $"Found {products.Count()} products matching '{keyword}'"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error searching products with keyword {keyword}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid product data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            var category = await _categoryRepository.GetByIdAsync(createDto.CategoryId);
            if (category == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Category with ID {createDto.CategoryId} not found"
                });
            }

            var product = _mapper.Map<Product>(createDto);
            product.CreatedAt = DateTime.UtcNow;
            product.IsActive = true;

            var createdProduct = await _productRepository.AddAsync(product);
            var productDto = _mapper.Map<ProductDto>(createdProduct);

            return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id },
                new ApiResponse<ProductDto>
                {
                    Success = true,
                    Message = "Product created successfully",
                    Data = productDto
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred while creating the product"
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateDto)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Product with ID {id} not found"
                });
            }

            if (updateDto.CategoryId != product.CategoryId)
            {
                var category = await _categoryRepository.GetByIdAsync(updateDto.CategoryId);
                if (category == null)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Category with ID {updateDto.CategoryId} not found"
                    });
                }
            }

            _mapper.Map(updateDto, product);
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Product updated successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating product {id}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred while updating the product"
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockDto stockDto)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Product with ID {id} not found"
                });
            }

            await _productRepository.UpdateStockAsync(id, stockDto.Quantity);
            
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Stock updated successfully. New stock: {product.StockQuantity - stockDto.Quantity}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating stock for product {id}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred"
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Product with ID {id} not found"
                });
            }

            // Soft delete
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await _productRepository.UpdateAsync(product);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Product deleted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting product {id}");
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "An error occurred while deleting the product"
            });
        }
    }
}

public class PaginationInfo
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class UpdateStockDto
{
    public int Quantity { get; set; }
}