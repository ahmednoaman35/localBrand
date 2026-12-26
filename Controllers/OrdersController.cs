using BlvckDistrict.API.DTOs;
using BlvckDistrict.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BlvckDistrict.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    private bool TryGetUserId(out int userId)
    {
        userId = 0;
        var raw =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return !string.IsNullOrEmpty(raw) && int.TryParse(raw, out userId);
    }

    // GET api/Orders — orders for the signed-in user (requires Bearer token)
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Missing or invalid user id in token." });

        var orders = await _orders.GetByUserAsync(userId);
        return Ok(orders);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("all")]
    public async Task<IActionResult> Getallorders()
    {
        var orders = await _orders.GetAllOrdersAsync();
        return Ok(orders);
    }

    // GET api/Orders/5
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Missing or invalid user id in token." });

        var order = await _orders.GetByIdAsync(id, userId);
        return order is null ? NotFound() : Ok(order);
    }

    // POST api/Orders
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Missing or invalid user id in token." });

        var order = await _orders.CreateAsync(userId, dto);
        if (order is null)
            return BadRequest(new { message = "Could not create order. Check product availability." });

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // PATCH api/Orders/5/status — admin only
    [Authorize(Roles = "admin")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var validStatuses = new[] { "pending", "confirmed", "shipped", "delivered", "cancelled" };
        if (!validStatuses.Contains(status))
            return BadRequest(new { message = "Invalid status value." });

        var ok = await _orders.UpdateStatusAsync(id, status);
        return ok ? NoContent() : NotFound(new { message = "Order not found, or already cancelled." });
    }
}
