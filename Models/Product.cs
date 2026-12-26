namespace BlvckDistrict.API.Models;

public class Product
{
    public int      Id          { get; set; }
    public string   Name        { get; set; } = string.Empty;
    public string?  Description { get; set; }
    public decimal  Price       { get; set; }
    public decimal? OldPrice    { get; set; }
    public int      Stock       { get; set; }   // used only when the product has no sizes
    public string?  Badge       { get; set; }   // "New Drop" | "Hot" | "Limited" | null
    public string?  ImageUrl    { get; set; }
    public bool     IsFeatured  { get; set; } = false;
    public bool     IsActive    { get; set; } = true;
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int      CategoryId  { get; set; }
    public Category Category    { get; set; } = null!;

    // Each size keeps its own stock
    public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
}

public class ProductSize
{
    public int     Id        { get; set; }
    public int     ProductId { get; set; }
    public Product Product   { get; set; } = null!;
    public string  Size      { get; set; } = string.Empty;
    public int     Stock     { get; set; }
    public int     Position  { get; set; }   // display order
}
