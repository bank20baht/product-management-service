using System.Diagnostics.CodeAnalysis;
using System.Text;
using Dapper;
using ProductManangent.Dto;
using ProductManangent.Entity;
using ProductManangent.IRepository;
using Shared.ApplicationErrors;
using Shared.DatabaseContext;

namespace ProductManangent.Repository;

[ExcludeFromCodeCoverage]
public class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;
    public async Task<Product> AddNewProductAsync(AddProductRequestBodyDto model, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        var sql = """
        INSERT INTO Products ([name], sku, price, stock, category)
        OUTPUT
            INSERTED.Id,
            INSERTED.[name],
            INSERTED.sku,
            INSERTED.price,
            INSERTED.stock,
            INSERTED.category,
            INSERTED.created_at
        VALUES
            (@name, @sku, @price, @stock, @category);
        """;

        var product = await connection.QuerySingleAsync<Product>(
            sql,
            new
            {
                model.name,
                model.sku,
                model.price,
                model.stock,
                model.category
            });

        return product;
    }

    public async Task<int> BulkUpdatePriceAsync(
        List<UpdateProductPriceRequestBodyDto> entity,
        CancellationToken cancellationToken)
    {
        if (entity is null || entity.Count == 0)
            return 0;

        await using var connection = _connectionFactory.CreateConnection();

        var sql = new StringBuilder();
        sql.AppendLine("UPDATE products");
        sql.AppendLine("SET price = CASE sku");

        for (var i = 0; i < entity.Count; i++)
        {
            sql.AppendLine($"WHEN @Sku{i} THEN @Price{i}");
        }

        sql.AppendLine("END");
        sql.AppendLine("WHERE sku IN (");

        for (var i = 0; i < entity.Count; i++)
        {
            sql.Append(i == 0 ? $"@Sku{i}" : $", @Sku{i}");
        }

        sql.AppendLine(");");

        var parameters = new DynamicParameters();

        for (var i = 0; i < entity.Count; i++)
        {
            parameters.Add($"Sku{i}", entity[i].sku);
            parameters.Add($"Price{i}", entity[i].price);
        }

        return await connection.ExecuteAsync(
            new CommandDefinition(
                sql.ToString(),
                parameters,
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<Product?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        var sql = @"SELECT * FROM Products WHERE sku = @sku";

        var result = await connection.QueryFirstOrDefaultAsync<Product>(
            sql,
            new { sku }
        );

        return result;

    }

    public async Task<bool> IsDuplicateSkuAsync(string sku, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        var sql = @"SELECT 1 FROM Products WHERE sku = @sku";

        var result = await connection.QueryAsync<int>(
            sql,
            new { sku }
        );

        return result.Any();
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

    public async Task<List<Product>> SearchProductAsync(
        string? keyword,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return [];
        }

        var sql = """
            SELECT *
            FROM Products
            WHERE sku LIKE @keyword
            OR name LIKE @keyword
        """;

        var param = new
        {
            keyword = $"%{keyword}%"
        };

        var result = (await connection.QueryAsync<Product>(
            sql,
            param
        )).ToList();

        return result;
    }

    public async Task<Product> SellProductStockAsync(string productId, decimal quantity, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        var sql = """
            UPDATE Products
            SET
                stock = stock - @quantity,
                updated_at = SYSDATETIMEOFFSET()
            OUTPUT
                INSERTED.id,
                INSERTED.[name],
                INSERTED.sku,
                INSERTED.price,
                INSERTED.stock,
                INSERTED.category,
                INSERTED.created_at,
                INSERTED.updated_at
            WHERE sku = @productId;
            """;

        var product = await connection.QuerySingleOrDefaultAsync<Product>(
            sql,
            new
            {
                productId,
                quantity
            }) ?? throw new NotFoundException("Product not found");
        return product;
    }
}