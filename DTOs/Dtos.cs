namespace BlvckDistrict.API.DTOs;

// ── Auth ──────────────────────────────────────────────────

public record RegisterDto(string Name, string Email, string Password, string? Phone);

public record LoginDto(string Email, string Password);

public record AuthResponseDto(string Token, string Name, string Email, string Role);

// ── Products ──────────────────────────────────────────────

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
    string   Category,
    string[] Sizes
);

public record CreateProductDto(
    string   Name,
    string?  Description,
    decimal  Price,
    decimal? OldPrice,
    int      Stock,
    string?  Badge,
    bool     IsFeatured,
    int      CategoryId,
    string[] Sizes
);

public record UpdateProductDto(
    string?   Name,
    string?   Description,
    decimal?  Price,
    decimal?  OldPrice,
    int?      Stock,
    string?   Badge,
    bool?     IsFeatured,
    int?      CategoryId,
    string[]? Sizes
);

// ── Orders ────────────────────────────────────────────────

public record CreateOrderDto(
    List<OrderItemDto> Items,
    string             Address,
    string             Phone,
    string?            Notes
);

public record OrderItemDto(int ProductId, int Quantity, string? Size);

public record OrderResponseDto(
    int                    Id,
    decimal                Total,
    string                 Status,
    string?                Address,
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
