using CatalogoAPI.Models;

namespace CatalogoAPI.Repositories.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAll(string? categoryName = null);
    Task<Product?> GetById(int id);
    Task<Product> Create(Product product);
    Task<Product?> Delete(int id);
}