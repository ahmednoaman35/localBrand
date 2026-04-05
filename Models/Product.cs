namespace BlvckDistrict.API.Models;

public class Product
{
    public int      Id          { get; set; }
    public string   Name        { get; set; } = string.Empty;
    public string?  Description { get; set; }
    public decimal  Price       { get; set; }
    public decimal? OldPrice    { get; set; }
    public int      Stock       { get; set; }
    public string?  Badge       { get; set; }   // "New Drop" | "Hot" | "Limited" | null
    public string?  ImageUrl    { get; set; }
    public bool     IsFeatured  { get; set; } = false;
    public bool     IsActive    { get; set; } = true;
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int      CategoryId  { get; set; }
    public Category Category    { get; set; } = null!;

    // Sizes stored as comma-separated string e.g. "S,M,L,XL"
    public string? Sizes { get; set; }
}
