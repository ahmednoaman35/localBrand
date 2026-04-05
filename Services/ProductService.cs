using BlvckDistrict.API.Data;
using BlvckDistrict.API.DTOs;
using BlvckDistrict.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BlvckDistrict.API.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(string? category, string? sort);
    Task<ProductDto?>      GetByIdAsync(int id);
    Task<ProductDto>       CreateAsync(CreateProductDto dto);
    Task<ProductDto?>      UpdateAsync(int id, UpdateProductDto dto);
    Task<bool>             DeleteAsync(int id);
    Task<string?>          SaveImageAsync(IFormFile file, int productId);
}

public class ProductService : IProductService
{
    private readonly AppDbContext   _db;
    private readonly IWebHostEnvironment _env;

    public ProductService(AppDbContext db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    public async Task<List<ProductDto>> GetAllAsync(string? category, string? sort)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category.Slug == category.ToLower());

        query = sort switch
        {
            "price_asc"  => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _            => query.OrderByDescending(p => p.CreatedAt)
        };

        return await query.Select(p => ToDto(p)).ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name        = dto.Name,
            Description = dto.Description,
            Price       = dto.Price,
            OldPrice    = dto.OldPrice,
            Stock       = dto.Stock,
            Badge       = dto.Badge,
            IsFeatured  = dto.IsFeatured,
            CategoryId  = dto.CategoryId,
            Sizes       = string.Join(",", dto.Sizes)
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        await _db.Entry(product).Reference(p => p.Category).LoadAsync();

        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return null;

        if (dto.Name        is not null) product.Name       = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Price       is not null) product.Price      = dto.Price.Value;
        if (dto.OldPrice    is not null) product.OldPrice   = dto.OldPrice;
        if (dto.Stock       is not null) product.Stock      = dto.Stock.Value;
        if (dto.Badge       is not null) product.Badge      = dto.Badge;
        if (dto.IsFeatured  is not null) product.IsFeatured = dto.IsFeatured.Value;
        if (dto.CategoryId  is not null) product.CategoryId = dto.CategoryId.Value;
        if (dto.Sizes       is not null) product.Sizes      = string.Join(",", dto.Sizes);

        await _db.SaveChangesAsync();
        await _db.Entry(product).Reference(p => p.Category).LoadAsync();

        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return false;

        product.IsActive = false;   // soft delete
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<string?> SaveImageAsync(IFormFile file, int productId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return null;

        var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "products");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{productId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var imageUrl = $"/uploads/products/{fileName}";
        product.ImageUrl = imageUrl;
        await _db.SaveChangesAsync();

        return imageUrl;
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.OldPrice,
        p.Stock,
        p.Badge,
        p.ImageUrl,
        p.IsFeatured,
        p.Category.Name,
        p.Sizes?.Split(',') ?? Array.Empty<string>()
    );
}
