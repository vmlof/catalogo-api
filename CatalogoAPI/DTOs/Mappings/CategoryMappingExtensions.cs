using CatalogoAPI.Models;

namespace CatalogoAPI.DTOs.Mappings;

public static class CategoryMappingExtensions
{
    public static Category ToEntity(this CategoryCreateDto dto)
    {
        return new Category
        {
            Name = dto.Name.ToLower(),
        };
    }

    public static CategoryDto ToDto(this Category entity)
    {
        return new CategoryDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    public static IEnumerable<CategoryDto> ToDtoList(this IEnumerable<Category> categories)
    {
        if (categories is null) return new List<CategoryDto>();
        return categories.Select(c => c.ToDto()).ToList();
    }
}