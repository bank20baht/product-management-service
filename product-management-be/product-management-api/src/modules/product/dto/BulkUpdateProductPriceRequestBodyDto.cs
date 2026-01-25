namespace ProductManangent.Dto;

public class UpdateProductPriceRequestBodyDto
{
    public string sku { get; set; } = null!;
    public decimal price { get; set; }
}