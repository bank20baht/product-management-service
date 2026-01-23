using Dapper;
using ProductManangent.Dto;
using ProductManangent.Entity;
using ProductManangent.IRepository;
using Shared.DatabaseContext;

namespace ProductManangent.Repository;

public class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;
    public Task<Product> AddNewProductAsync(Product model, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkUpdatePriceAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsDuplicateSkuAsync(string sku, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Product>> ListProductAsync(ListProductQueryParams param, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();

        var whereClauses = new List<string>
        {
           
        };

        if (!string.IsNullOrEmpty(param.category))
        {
            whereClauses.Add("category = @category");
            parameters.Add("category", param.category);
        }

        var whereSql = whereClauses.Count > 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";

        var sql = $"SELECT * FROM Products {whereSql}";
        var result = (await connection.QueryAsync<Product>(sql, parameters)).ToList();
        return result;
    }

    public Task<List<Product>> SearchProductAsync(string keyword, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateProductAsync(string productId, decimal quantity, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}