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

    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = await _products.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT api/products/5  [admin only]
    [HttpPut("{id}")]

    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var product = await _products.UpdateAsync(id, dto);
        return product is null ? NotFound() : Ok(product);
    }

    // DELETE api/products/5  [admin only]
    [HttpDelete("{id}")]
   
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _products.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }

    // POST api/products/5/image  [admin only]
    [HttpPost("{id}/image")]

    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file.Length == 0) return BadRequest(new { message = "No file provided." });

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest(new { message = "Only JPEG, PNG and WebP are allowed." });

        var url = await _products.SaveImageAsync(file, id);
        return url is null ? NotFound() : Ok(new { imageUrl = url });
    }
}
