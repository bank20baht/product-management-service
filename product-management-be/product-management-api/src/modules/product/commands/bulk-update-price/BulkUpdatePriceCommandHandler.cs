using MediatR;
using ProductManangent.IRepository;

namespace ProductManangent.CommandHandler;

public class BulkUpdatePriceCommandHandler(IProductRepository productRepository) : IRequestHandler<BulkUpdatePriceCommand, int>
{
    private readonly IProductRepository _productRepository = productRepository;
    public async Task<int> Handle(BulkUpdatePriceCommand request, CancellationToken cancellationToken)
    {
        var result = await _productRepository.BulkUpdatePriceAsync(request.Body, cancellationToken);
        return result;
    }
}