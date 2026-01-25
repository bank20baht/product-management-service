using ProductManangent.Dto;
using ProductManangent.Entity;
namespace ProductManangent.IRepository;

public interface IProductRepository
{
    Task<List<Product>> ListProductAsync(ListProductQueryParams param, CancellationToken cancellationToken);
    Task<Product?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken);
    Task<bool> IsDuplicateSkuAsync(string sku, CancellationToken cancellationToken);
    Task<Product> AddNewProductAsync(AddProductRequestBodyDto model, CancellationToken cancellationToken);
    Task<Product> SellProductStockAsync(string productId, decimal quantity, CancellationToken cancellationToken);
    Task<List<Product>> SearchProductAsync(string? keyword, CancellationToken cancellationToken);
    Task<int> BulkUpdatePriceAsync(List<UpdateProductPriceRequestBodyDto> entity, CancellationToken cancellationToken);
}