using System.ComponentModel.DataAnnotations;

namespace BlvckDistrict.API.DTOs;

// ── Auth ──────────────────────────────────────────────────

public record RegisterDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(72, MinimumLength = 8, ErrorMessage = "Password must be 8 to 72 characters.")] string Password,
    [StringLength(30)] string? Phone
);

public record LoginDto([Required] string Email, [Required] string Password);

public record AuthResponseDto(string Token, string Name, string Email, string Role);

// ── Products ──────────────────────────────────────────────

public record SizeStockDto(string Size, int Stock);

// Stock = null keeps the current stock of an existing size (0 for a new one)
public record SizeStockInput(
    [Required, StringLength(30)] string Size,
    [Range(0, 1000000)] int? Stock
);

public record ProductDto(
    int      Id,
    string   Name,
    string?  Description,
    decimal  Price,
    decimal? OldPrice,
    int      Stock,
    string?  Badge,
    string?  ImageUrl,
    bool     IsFeatured,
    int      CategoryId,
    string   Category,
    List<SizeStockDto> Sizes
);

public record CreateProductDto(
    [Required, StringLength(200)] string Name,
    string?  Description,
    [Range(0.01, 1000000)] decimal Price,
    [Range(0, 1000000)] decimal? OldPrice,
    [Range(0, 1000000)] int Stock,
    string?  Badge,
    bool     IsFeatured,
    int      CategoryId,
    [MaxLength(50)] List<SizeStockInput>? Sizes
);

public record UpdateProductDto(
    [StringLength(200, MinimumLength = 1)] string? Name,
    string?   Description,
    [Range(0.01, 1000000)] decimal? Price,
    [Range(0, 1000000)] decimal? OldPrice,
    [Range(0, 1000000)] int? Stock,
    string?   Badge,
    bool?     IsFeatured,
    int?      CategoryId,
    [MaxLength(50)] List<SizeStockInput>? Sizes
);

// ── Orders ────────────────────────────────────────────────

public record CreateOrderDto(
    [Required, MinLength(1), MaxLength(50)] List<OrderItemDto> Items,
    [Required, StringLength(500)] string Address,
    [Required, StringLength(30)] string Phone,
    [StringLength(1000)] string? Notes
);

public record OrderItemDto(
    int ProductId,
    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")] int Quantity,
    [StringLength(30)] string? Size
);

public record OrderResponseDto(
    int                    Id,
    decimal                Total,
    string                 Status,
    string?                Address,
    string?                Phone,
    string?                Notes,
    string                 CustomerName,
    string                 CustomerEmail,
    DateTime               CreatedAt,
    List<OrderItemResponseDto> Items
);

public record OrderItemResponseDto(
    string  ProductName,
    string? ImageUrl,
    int     Quantity,
    string? Size,
    decimal UnitPrice
);

// ── Users ─────────────────────────────────────────────────

public record UserProfileDto(int Id, string Name, string Email, string? Phone, string? Address, DateTime CreatedAt);

public record UpdateProfileDto(string? Name, string? Phone, string? Address);
