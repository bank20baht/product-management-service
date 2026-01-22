using ProductManangent.Entity;
namespace ProductManangent.IRepository;

public interface IProductRepository
{
    Task<List<Product>> listProductAsync(string name, string sku, int price, decimal stock, string category, CancellationToken cancellationToken);
}