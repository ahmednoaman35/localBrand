using BlvckDistrict.API.Data;
using BlvckDistrict.API.DTOs;
using BlvckDistrict.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BlvckDistrict.API.Services;

public interface IOrderService
{
    Task<OrderResponseDto?>      CreateAsync(int userId, CreateOrderDto dto);
    Task<List<OrderResponseDto>> GetByUserAsync(int userId);
    Task<OrderResponseDto?>      GetByIdAsync(int id, int userId);
    Task<bool>                   UpdateStatusAsync(int id, string status);  // admin
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderResponseDto?> CreateAsync(int userId, CreateOrderDto dto)
    {
        // Validate all products exist and have enough stock
        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products   = await _db.Products.Include(p => p.Sizes)
            .Where(p => productIds.Contains(p.Id) && p.IsActive).ToListAsync();

        if (products.Count != productIds.Count)
            return null;   // some products not found

        // Match every line to a real size (null when the product has no sizes)
        var lines = new List<(Product Product, string? Size, int Quantity)>();
        foreach (var item in dto.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            string? size = null;
            if (product.Sizes.Count > 0)
            {
                size = product.Sizes.FirstOrDefault(s => s.Size == item.Size)?.Size;
                if (size is null)
                    return null;   // missing or unknown size
            }
            lines.Add((product, size, item.Quantity));
        }

        // Rolled back automatically if we return before CommitAsync
        await using var tx = await _db.Database.BeginTransactionAsync();

        // Reserve stock in the database so two simultaneous orders cannot sell the same piece
        foreach (var line in lines.GroupBy(l => (l.Product.Id, l.Size))
                                  .OrderBy(g => g.Key.Id).ThenBy(g => g.Key.Size, StringComparer.Ordinal))
        {
            var quantity = line.Sum(l => l.Quantity);
            if (await ChangeStockAsync(line.Key.Id, line.Key.Size, -quantity) == 0)
                return null;   // not enough stock
        }

        var order = new Order
        {
            UserId  = userId,
            Address = dto.Address,
            Phone   = dto.Phone,
            Notes   = dto.Notes,
        };

        decimal total = 0;
        foreach (var (product, size, quantity) in lines)
        {
            var item = new OrderItem
            {
                ProductId = product.Id,
                Quantity  = quantity,
                Size      = size,
                UnitPrice = product.Price
            };

            total += product.Price * quantity;
            order.Items.Add(item);
        }

        order.Total = total;
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetByIdAsync(order.Id, userId);
    }

    public async Task<List<OrderResponseDto>> GetByUserAsync(int userId)
    {
        var orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(ToDto).ToList();
    }
    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(ToDto).ToList();
    }
    public async Task<OrderResponseDto?> GetByIdAsync(int id, int userId)
    {
        var order = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        return order is null ? null : ToDto(order);
    }

  
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();

        // A cancelled order is final: its stock has already been returned
        var changed = await _db.Orders
            .Where(o => o.Id == id && o.Status != "cancelled")
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, status));
        if (changed == 0) return false;

        if (status == "cancelled")
        {
            var lines = await _db.OrderItems
                .Where(i => i.OrderId == id)
                .GroupBy(i => new { i.ProductId, i.Size })
                .Select(g => new { g.Key.ProductId, g.Key.Size, Quantity = g.Sum(i => i.Quantity) })
                .ToListAsync();
            foreach (var line in lines.OrderBy(l => l.ProductId).ThenBy(l => l.Size, StringComparer.Ordinal))
                await ChangeStockAsync(line.ProductId, line.Size, line.Quantity);
        }

        await tx.CommitAsync();
        return true;
    }

    // Atomic change in the database. Returns 0 when it would take the stock below zero.
    private Task<int> ChangeStockAsync(int productId, string? size, int delta) =>
        size is null
            ? _db.Products
                .Where(p => p.Id == productId && p.Stock + delta >= 0)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + delta))
            : _db.ProductSizes
                .Where(p => p.ProductId == productId && p.Size == size && p.Stock + delta >= 0)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + delta));

    private static OrderResponseDto ToDto(Order o) => new(
        o.Id,
        o.Total,
        o.Status,
        o.Address,
        o.Phone,
        o.Notes,
        o.User.Name,
        o.User.Email,
        o.CreatedAt,
        o.Items.Select(i => new OrderItemResponseDto(
            i.Product.Name,
            i.Product.ImageUrl,
            i.Quantity,
            i.Size,
            i.UnitPrice
        )).ToList()
    );


}
