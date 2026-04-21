using CatalogoAPI.Models;

namespace CatalogoAPI.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAll();
    Task<Category> Create(Category category);
    Task<Category?> GetById(int id);
    Task<Category?> Delete(int id);
}