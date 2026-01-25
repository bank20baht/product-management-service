using System.Diagnostics.CodeAnalysis;

namespace ProductManangent.Entity;

[ExcludeFromCodeCoverage]
public class Product
{
    public string name { get; set; }
    public string sku { get; set; }
    public decimal price { get; set; }
    public int stock { get; set; }
    public string category { get; set; }
    public DateTimeOffset created_at { get; set; }
    public DateTimeOffset? updated_at { get; set; }
}
