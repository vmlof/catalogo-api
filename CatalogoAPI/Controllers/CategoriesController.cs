using CatalogoAPI.DTOs;
using CatalogoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var categoriesDto = await _categoryService.GetCategories();

        if (categoriesDto == null) return NotFound("categorias não encontradas.");

        return Ok(categoriesDto);
    }

    [HttpGet("{id:int}", Name = "GetCategory")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var categoryDto = await _categoryService.GetCategoryById(id);
        if (categoryDto is null) return NotFound("categoria não encontrada.");

        return Ok(categoryDto);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CategoryCreateDto? categoryDto)
    {
        if (categoryDto == null) return BadRequest("dados inválidos.");

        var createdCategoryDto = await _categoryService.AddCategory(categoryDto);

        return CreatedAtRoute("GetCategory", new { id = createdCategoryDto.Id }, createdCategoryDto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CategoryDto>> DeleteCategory(int id)
    {
        try
        {
            var categoryDeleted = await _categoryService.RemoveCategory(id);

            if (categoryDeleted is null) return NotFound("categoria não encontrada.");

            return Ok(categoryDeleted);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}