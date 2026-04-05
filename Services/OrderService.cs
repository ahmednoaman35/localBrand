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
        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products   = await _db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();

        if (products.Count != productIds.Count)
            return null;   // some products not found

        var order = new Order
        {
            UserId  = userId,
            Address = dto.Address,
            Phone   = dto.Phone,
            Notes   = dto.Notes,
        };

        decimal total = 0;
        foreach (var itemDto in dto.Items)
        {
            var product = products.First(p => p.Id == itemDto.ProductId);

            if (product.Stock < itemDto.Quantity)
                return null;   // not enough stock

            product.Stock -= itemDto.Quantity;

            var item = new OrderItem
            {
                ProductId = product.Id,
                Quantity  = itemDto.Quantity,
                Size      = itemDto.Size,
                UnitPrice = product.Price
            };

            total += product.Price * itemDto.Quantity;
            order.Items.Add(item);
        }

        order.Total = total;
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(order.Id, userId);
    }

    public async Task<List<OrderResponseDto>> GetByUserAsync(int userId)
    {
        var orders = await _db.Orders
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
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        return order is null ? null : ToDto(order);
    }

  
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return false;

        order.Status = status;
        await _db.SaveChangesAsync();
        return true;
    }

    private static OrderResponseDto ToDto(Order o) => new(
        o.Id,
        o.Total,
        o.Status,
        o.Address,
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
