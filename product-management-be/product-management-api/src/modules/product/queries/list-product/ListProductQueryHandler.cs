using MediatR;
using ProductManangent.Dto;
using ProductManangent.Entity;
using ProductManangent.IRepository;
using ProductManangent.Query;

namespace ProductManangent.QueryHandler;

public class ListProductQueryHandler(IProductRepository productRepository) : IRequestHandler<ListProductQuery, List<ProductRequestResponseDto>>
{
    private readonly IProductRepository _productRepository = productRepository;

    public async Task<List<ProductRequestResponseDto>> Handle(ListProductQuery request, CancellationToken cancellationToken)
    {
        var result = await _productRepository.ListProductAsync(request.Params, cancellationToken);
        return result.Select(x => new ProductRequestResponseDto
        {
            name = x.name,
            sku = x.sku,
            price = x.price,
            stock = x.stock,
            category = x.category,
            createdAt = x.created_at.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'")
        }).ToList();
    }
}