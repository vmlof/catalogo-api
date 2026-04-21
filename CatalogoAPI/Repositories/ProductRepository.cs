using CatalogoAPI.Context;
using CatalogoAPI.Models;
using CatalogoAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CatalogoAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAll(string? categoryName = null)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(c => c.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            query = query.Where(p => p.Category.Name.ToLower().Contains(categoryName.ToLower()));
        }

        return await query.ToListAsync();
    }

    public async Task<Product> Create(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> GetById(int id)
    {
        return await _context.Products
            .Include(c => c.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> Delete(int id)
    {
        var product = await GetById(id);
        if (product is null) return null;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return product;
    }
}