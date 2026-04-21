using System.ComponentModel.DataAnnotations;

namespace CatalogoAPI.DTOs;

public class CategoryCreateDto
{
    [Required] [StringLength(100)] public string Name { get; set; } = string.Empty;
}