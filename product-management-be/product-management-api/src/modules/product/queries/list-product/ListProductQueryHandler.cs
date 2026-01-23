using MediatR;
using ProductManangent.Entity;
using ProductManangent.IRepository;
using ProductManangent.Query;

namespace ProductManangent.QueryHandler;

public class ListProductQueryHandler(IProductRepository productRepository) : IRequestHandler<ListProductQuery, List<Product>>
{
    private readonly IProductRepository _productRepository = productRepository;
    public async Task<List<Product>> Handle(ListProductQuery request, CancellationToken cancellationToken)
    {
        var result = await _productRepository.ListProductAsync(request.Params, cancellationToken);
        return result;
    }
}