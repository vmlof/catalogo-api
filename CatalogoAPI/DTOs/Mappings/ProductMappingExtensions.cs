using CatalogoAPI.Models;

namespace CatalogoAPI.DTOs.Mappings;

public static class ProductMappingExtensions
{
    public static Product ToEntity(this ProductCreateDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static ProductDto ToDto(this Product entity, string? categoryName = null)
    {
        return new ProductDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            Stock = entity.Stock,
            CategoryId = entity.CategoryId,
            CategoryName =  categoryName
        };
    }

    public static IEnumerable<ProductDto> ToDtoList(this IEnumerable<Product> products)
    {
        if (products is null) return new List<ProductDto>();
        return products.Select(p => p.ToDto(p.Category?.Name)).ToList();
    }
    
}