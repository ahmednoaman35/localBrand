namespace BlvckDistrict.API.Models;

public class Order
{
    public int      Id          { get; set; }
    public int      UserId      { get; set; }
    public User     User        { get; set; } = null!;
    public decimal  Total       { get; set; }
    public string   Status      { get; set; } = "pending"; // pending | confirmed | shipped | delivered | cancelled
    public string?  Address     { get; set; }
    public string?  Phone       { get; set; }
    public string?  Notes       { get; set; }
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int     Id        { get; set; }
    public int     OrderId   { get; set; }
    public Order   Order     { get; set; } = null!;
    public int     ProductId { get; set; }
    public Product Product   { get; set; } = null!;
    public int     Quantity  { get; set; }
    public string? Size      { get; set; }
    public decimal UnitPrice { get; set; }   // price at time of purchase
}
