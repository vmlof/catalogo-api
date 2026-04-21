namespace CatalogoAPI.DTOs;

public class ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public float Stock { get; init; }
    public int CategoryId { get; init; }
    public string? CategoryName { get; init; }
}