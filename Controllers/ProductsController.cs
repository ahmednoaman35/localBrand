using BlvckDistrict.API.DTOs;
using BlvckDistrict.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlvckDistrict.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products) => _products = products;

    // GET api/products?category=tops&sort=price_asc
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? sort)
    {
        var list = await _products.GetAllAsync(category, sort);
        return Ok(list);
    }

    // GET api/products/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    // POST api/products  [admin only]
    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        if (!await _products.CategoryExistsAsync(dto.CategoryId))
            return BadRequest(new { message = "Category does not exist." });

        if (HasDuplicateSizes(dto.Sizes))
            return BadRequest(new { message = "Each size can be listed only once." });

        var product = await _products.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT api/products/5  [admin only]
    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        if (dto.CategoryId is int categoryId && !await _products.CategoryExistsAsync(categoryId))
            return BadRequest(new { message = "Category does not exist." });

        if (HasDuplicateSizes(dto.Sizes))
            return BadRequest(new { message = "Each size can be listed only once." });

        var product = await _products.UpdateAsync(id, dto);
        return product is null ? NotFound() : Ok(product);
    }

    // DELETE api/products/5  [admin only]
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _products.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }

    // POST api/products/5/image  [admin only]
    [HttpPost("{id}/image")]
    [Authorize(Roles = "admin")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file.Length == 0) return BadRequest(new { message = "No file provided." });

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new { message = "Image must be 5 MB or smaller." });

        // Trust the file's bytes, not the name or content type sent by the client
        var extension = await DetectImageExtensionAsync(file);
        if (extension is null)
            return BadRequest(new { message = "Only JPEG, PNG and WebP are allowed." });

        var url = await _products.SaveImageAsync(file, id, extension);
        return url is null ? NotFound() : Ok(new { imageUrl = url });
    }

    private static bool HasDuplicateSizes(List<SizeStockInput>? sizes) =>
        sizes is not null &&
        sizes.Select(s => s.Size.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != sizes.Count;

    private static async Task<string?> DetectImageExtensionAsync(IFormFile file)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        if (read < header.Length) return null;

        if (header.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
        if (header.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return ".png";
        if (header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }
}
