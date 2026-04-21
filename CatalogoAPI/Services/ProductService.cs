using CatalogoAPI.DTOs;
using CatalogoAPI.DTOs.Mappings;
using CatalogoAPI.Repositories.Interfaces;
using CatalogoAPI.Services.Interfaces;

namespace CatalogoAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ProductDto>> GetProducts(string? categoryName = null)
    {
        var productsEntity = await _productRepository.GetAll(categoryName);
        return productsEntity.ToDtoList();
    }

    public async Task<ProductDto?> GetProductById(int id)
    {
        var productEntity = await _productRepository.GetById(id);
        if (productEntity is null) return null;

        return productEntity.ToDto(productEntity.Category?.Name);
    }

    public async Task<ProductDto?> AddProduct(ProductCreateDto productDto)
    {
        var category = await _categoryRepository.GetById(productDto.CategoryId);
        if (category is null) return null;

        var product = await _productRepository.Create(productDto.ToEntity());

        return product.ToDto(category.Name);
    }

    public async Task<ProductDto?> RemoveProduct(int id)
    {
        var productDeleted = await _productRepository.Delete(id);
        return productDeleted?.ToDto(productDeleted.Category?.Name);
    }
}