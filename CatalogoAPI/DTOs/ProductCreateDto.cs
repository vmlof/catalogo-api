using System.ComponentModel.DataAnnotations;

namespace CatalogoAPI.DTOs;

public class ProductCreateDto
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória")]
    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "O estoque é obrigatório")]
    [Range(0, float.MaxValue, ErrorMessage = "O estoque não pode ser negativo")]
    public float Stock { get; set; }

    [Required(ErrorMessage = "O id da categoria é obrigatório")]
    public int CategoryId { get; set; }
}