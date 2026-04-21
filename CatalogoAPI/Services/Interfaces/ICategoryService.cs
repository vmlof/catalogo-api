using CatalogoAPI.DTOs;

namespace CatalogoAPI.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetCategories();
    Task<CategoryDto?> GetCategoryById(int id);
    Task<CategoryDto> AddCategory(CategoryCreateDto category);
    Task<CategoryDto?> RemoveCategory(int id);
}