using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileUploadApp.Data;
using FileUploadApp.Models;

namespace FileUploadApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
    {
        var products = await _context.Products
            .Include(p => p.Photos.OrderBy(ph => ph.SortOrder))
            .ToListAsync();

        return Ok(products.Select(p => MapToDto(p)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(int id)
    {
        var product = await _context.Products
            .Include(p => p.Photos.OrderBy(ph => ph.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return NotFound(new { message = $"Product {id} not found." });

        return Ok(MapToDto(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> Create([FromBody] ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, MapToDto(product));
    }

    private ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Photos = product.Photos.Select(ph => new ProductPhotoResponseDto
            {
                Id = ph.Id,
                ProductId = ph.ProductId,
                FileName = ph.FileName,
                ContentType = ph.ContentType,
                FileSize = ph.FileSize,
                IsMain = ph.IsMain,
                SortOrder = ph.SortOrder,
                UploadedAt = ph.UploadedAt,
                Url = $"{Request.Scheme}://{Request.Host}/uploads/products/{ph.StoredFileName}"
            }).ToList()
        };
    }
}
