using EventBooking.Application.Common;
using EventBooking.Application.DTOs.Categories;
using EventBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService)
        => _categoryService = categoryService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _categoryService.GetAll();
        return Ok(ApiResponse<IReadOnlyList<CategoryDto>>.Ok(items));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _categoryService.GetById(id);
        return Ok(ApiResponse<CategoryDto>.Ok(item));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var created = await _categoryService.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<CategoryDto>.Ok(created, "Category created successfully."));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        var updated = await _categoryService.Update(id, dto);
        return Ok(ApiResponse<CategoryDto>.Ok(updated, "Category updated successfully."));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.Delete(id);
        return Ok(ApiResponse<object?>.Ok(null, "Category deleted successfully."));
    }
}