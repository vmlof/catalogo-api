using CatalogoAPI.DTOs;
using CatalogoAPI.DTOs.Mappings;
using CatalogoAPI.Repositories.Interfaces;
using CatalogoAPI.Services.Interfaces;

namespace CatalogoAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryDto>> GetCategories()
    {
        var categoriesEntity = await _categoryRepository.GetAll();
        return categoriesEntity.ToDtoList();
    }


    public async Task<CategoryDto?> GetCategoryById(int id)
    {
        var categoryEntity = await _categoryRepository.GetById(id);
        return categoryEntity?.ToDto();
    }

    public async Task<CategoryDto> AddCategory(CategoryCreateDto categoryDto)
    {
        var categoryEntity = categoryDto.ToEntity();
        var createdCategory = await _categoryRepository.Create(categoryEntity);
        return createdCategory.ToDto();
    }

    public async Task<CategoryDto?> RemoveCategory(int id)
    {
        var categoryDeleted = await _categoryRepository.Delete(id);
        return categoryDeleted?.ToDto();
    }
}