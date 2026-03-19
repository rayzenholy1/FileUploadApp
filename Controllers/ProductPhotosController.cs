using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileUploadApp.Data;
using FileUploadApp.Models;
using FileUploadApp.Services;

namespace FileUploadApp.Controllers;

[ApiController]
[Route("api/products/{productId:int}/photos")]
public class ProductPhotosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IFileService _fileService;
    private const string Subfolder = "products";

    public ProductPhotosController(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductPhotoResponseDto>>> GetAll(int productId)
    {
        var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
            return NotFound(new { message = $"Product {productId} not found." });

        var photos = await _context.ProductPhotos
            .Where(p => p.ProductId == productId)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.UploadedAt)
            .Select(p => MapToDto(p, Request))
            .ToListAsync();

        return Ok(photos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductPhotoResponseDto>> GetById(int productId, int id)
    {
        var photo = await _context.ProductPhotos
            .FirstOrDefaultAsync(p => p.Id == id && p.ProductId == productId);

        if (photo is null)
            return NotFound(new { message = $"Photo {id} not found for product {productId}." });

        return Ok(MapToDto(photo, Request));
    }

    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<ActionResult<ProductPhotoResponseDto>> Upload(int productId, IFormFile file)
    {
        var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
            return NotFound(new { message = $"Product {productId} not found." });

        if (file is null || file.Length == 0)
            return BadRequest(new { message = "No file provided." });

        if (!_fileService.IsValidImage(file))
            return BadRequest(new { message = "Invalid file. Allowed: JPEG, PNG, WEBP, GIF. Max size: 10 MB." });

        var (storedFileName, contentType, fileSize) = await _fileService.SaveFileAsync(file, Subfolder);

        var hasMain = await _context.ProductPhotos.AnyAsync(p => p.ProductId == productId && p.IsMain);
        var maxSort = await _context.ProductPhotos
            .Where(p => p.ProductId == productId)
            .Select(p => (int?)p.SortOrder)
            .MaxAsync() ?? -1;

        var photo = new ProductPhoto
        {
            ProductId = productId,
            FileName = file.FileName,
            StoredFileName = storedFileName,
            ContentType = contentType,
            FileSize = fileSize,
            IsMain = !hasMain,
            SortOrder = maxSort + 1,
            UploadedAt = DateTime.UtcNow
        };

        _context.ProductPhotos.Add(photo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { productId, id = photo.Id }, MapToDto(photo, Request));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductPhotoResponseDto>> Update(int productId, int id, [FromBody] PhotoUpdateDto dto)
    {
        var photo = await _context.ProductPhotos
            .FirstOrDefaultAsync(p => p.Id == id && p.ProductId == productId);

        if (photo is null)
            return NotFound(new { message = $"Photo {id} not found for product {productId}." });

        if (dto.IsMain == true)
        {
            var currentMain = await _context.ProductPhotos
                .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsMain && p.Id != id);

            if (currentMain is not null)
                currentMain.IsMain = false;

            photo.IsMain = true;
        }

        if (dto.SortOrder.HasValue)
            photo.SortOrder = dto.SortOrder.Value;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(photo, Request));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int productId, int id)
    {
        var photo = await _context.ProductPhotos
            .FirstOrDefaultAsync(p => p.Id == id && p.ProductId == productId);

        if (photo is null)
            return NotFound(new { message = $"Photo {id} not found for product {productId}." });

        _fileService.DeleteFile(photo.StoredFileName, Subfolder);
        _context.ProductPhotos.Remove(photo);

        if (photo.IsMain)
        {
            var nextPhoto = await _context.ProductPhotos
                .Where(p => p.ProductId == productId && p.Id != id)
                .OrderBy(p => p.SortOrder)
                .FirstOrDefaultAsync();

            if (nextPhoto is not null)
                nextPhoto.IsMain = true;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/set-main")]
    public async Task<ActionResult<ProductPhotoResponseDto>> SetMain(int productId, int id)
    {
        var photo = await _context.ProductPhotos
            .FirstOrDefaultAsync(p => p.Id == id && p.ProductId == productId);

        if (photo is null)
            return NotFound(new { message = $"Photo {id} not found for product {productId}." });

        var currentMain = await _context.ProductPhotos
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsMain && p.Id != id);

        if (currentMain is not null)
            currentMain.IsMain = false;

        photo.IsMain = true;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(photo, Request));
    }

    private static ProductPhotoResponseDto MapToDto(ProductPhoto photo, HttpRequest request)
    {
        return new ProductPhotoResponseDto
        {
            Id = photo.Id,
            ProductId = photo.ProductId,
            FileName = photo.FileName,
            ContentType = photo.ContentType,
            FileSize = photo.FileSize,
            IsMain = photo.IsMain,
            SortOrder = photo.SortOrder,
            UploadedAt = photo.UploadedAt,
            Url = $"{request.Scheme}://{request.Host}/uploads/products/{photo.StoredFileName}"
        };
    }
}
