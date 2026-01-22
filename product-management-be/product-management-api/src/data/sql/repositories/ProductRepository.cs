using ProductManangent.Entity;
using ProductManangent.IRepository;

namespace ProductManangent.Repository;

public class ProductRepository : IProductRepository
{
    public Task<List<Product>> listProductAsync(string name, string sku, int price, decimal stock, string category, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}