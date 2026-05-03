using System.Net;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepo _categoryRepository;
    private readonly IMapper _mapper;

    public CategoriesController(ICategoryRepo categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryRepository.GetAllAsync();
        var categoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        return Ok(new { success = true, data = categoriesDto });
    }

    [HttpGet("main")]
    public async Task<IActionResult> GetMainCategories()
    {
        var categories = await _categoryRepository.GetMainCategoriesAsync();
        var categoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        return Ok(new { success = true, data = categoriesDto });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Category not found" });

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return Ok(new { success = true, data = categoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto createDto)
    {
        var category = _mapper.Map<Category>(createDto);
        category.CreatedAt = DateTime.UtcNow;
        category.IsActive = true;

        var created = await _categoryRepository.AddAsync(category);
        var categoryDto = _mapper.Map<CategoryDto>(created);

        return CreatedAtAction(nameof(GetCategoryById), new { id = created.Id }, 
            new { success = true, data = categoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto updateDto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Category not found" });

        category.Name = updateDto.Name;
        category.Description = updateDto.Description;
        category.ParentCategoryId = updateDto.ParentCategoryId;
        await _categoryRepository.UpdateAsync(category);
        return Ok(new { success = true, message = "Category updated successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Category not found" });

        category.IsActive = false;
        await _categoryRepository.UpdateAsync(category);
        return Ok(new { success = true, message = "Category deleted successfully" });
    }
}

public class UpdateCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? ParentCategoryId { get; set; }
}