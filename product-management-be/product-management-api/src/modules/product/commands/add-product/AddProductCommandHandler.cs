using MediatR;
using ProductManangent.Command;
using ProductManangent.Dto;
using ProductManangent.Entity;
using ProductManangent.IRepository;

namespace ProductManangent.CommandHandler;

public class AddProductCommandHandler(IProductRepository productRepository) : IRequestHandler<AddProductCommand, AddProductResponseBodyDto>
{
    private readonly IProductRepository _productRepository = productRepository;

    public async Task<AddProductResponseBodyDto> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var result = await _productRepository.AddNewProductAsync(request.Body, cancellationToken);
        return new AddProductResponseBodyDto
        {
            name = result.name,
            sku = result.sku,
            price = result.price,
            stock = result.stock,
            category = result.category,
            createdAt = result.created_at.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'")
        };
    }
}