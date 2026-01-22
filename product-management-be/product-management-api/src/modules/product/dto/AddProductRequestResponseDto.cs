namespace ProductManangent.Dto;

public class AddProductRequestResponseDto
{
    public string name { get; set; }
    public string sku { get; set; }
    public decimal price { get; set; }
    public int stock { get; set; }
    public string category { get; set; }
    public string createdAt { get; set; }
}

