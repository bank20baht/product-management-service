using MediatR;
using ProductManangent.Dto;
using ProductManangent.IRepository;
using ProductManangent.Query;

namespace ProductManangent.QueryHandler;

public class SearchProductQueryHandler(IProductRepository productRepository) : IRequestHandler<SearchProductQuery, List<ProductRequestResponseDto>>
{
    private readonly IProductRepository _productRepository = productRepository;
    public async Task<List<ProductRequestResponseDto>> Handle(SearchProductQuery request, CancellationToken cancellationToken)
    {
        var result = await _productRepository.SearchProductAsync(request.Params.keyword, cancellationToken);
        return result.Select(x => new ProductRequestResponseDto
        {
            name = x.name,
            sku = x.sku,
            price = x.price,
            stock = x.stock,
            category = x.category,
            createdAt = x.created_at.ToString()
        }).ToList();
    }
}