namespace ProductManangent.Dto;

public class AddProductResponseBodyDto
{
    public string name { get; set; } = null!;
    public string sku { get; set; } = null!;
    public decimal price { get; set; }
    public int stock { get; set; }
    public string category { get; set; } = null!;
    public string createdAt { get; set; } = null!;
}