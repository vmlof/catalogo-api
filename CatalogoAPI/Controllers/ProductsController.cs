using CatalogoAPI.DTOs;
using CatalogoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] string? categoryName)
    {
        var productsDto = await _productService.GetProducts(categoryName);

        if (productsDto is null || !productsDto.Any()) return NotFound("produtos não encontrados.");

        return Ok(productsDto);
    }

    [HttpGet("{id}", Name = "GetProduct")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var productDto = await _productService.GetProductById(id);

        if (productDto is null) return NotFound("produto não encontrado.");
        return Ok(productDto);
    }


    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(ProductCreateDto? productDto)
    {
        if (productDto is null) return BadRequest("dados inválidos.");

        var createdProduct = await _productService.AddProduct(productDto);

        return CreatedAtRoute("GetProduct", new { id = createdProduct.Id }, createdProduct);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ProductDto>> DeleteProduct(int id)
    {
        var productDeleted = await _productService.RemoveProduct(id);

        if (productDeleted is null) return NotFound("produto não encontrado.");

        return Ok(productDeleted);
    }
}