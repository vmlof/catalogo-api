using CatalogoAPI.DTOs;

namespace CatalogoAPI.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetProducts(string? categoryName = null);
    Task<ProductDto?> GetProductById(int id);
    Task<ProductDto?> AddProduct(ProductCreateDto product);
    Task<ProductDto?> RemoveProduct(int id);
}