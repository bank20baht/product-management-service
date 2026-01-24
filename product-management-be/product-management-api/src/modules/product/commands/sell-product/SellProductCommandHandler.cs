using MediatR;
using ProductManangent.Command;
using ProductManangent.Dto;
using ProductManangent.IRepository;
using Shared.ApplicationErrors;

namespace ProductManangent.CommandHandler;

public class SellProductCommandHandler(IProductRepository productRepository) : IRequestHandler<SellProductCommand, ProductRequestResponseDto>
{
    private readonly IProductRepository _productRepository = productRepository;
    public async Task<ProductRequestResponseDto> Handle(SellProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetProductBySkuAsync(request.Body.sku, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product {request.Body.sku} not found");
        }
        if (product.stock == 0)
        {
            throw new NotEnoughProduct($"Product {request.Body.sku} มีสินค้าใน stock ไม่เพียงพอ");
        }
        if (product.stock - request.Body.quantity < 0)
        {
            throw new NotEnoughProduct($"Product {request.Body.sku} มีสินค้าใน stock ไม่เพียงพอกับการขายครั้งนี้");
        }
        var result = await _productRepository.SellProductStockAsync(request.Body.sku, request.Body.quantity, cancellationToken);
        return new ProductRequestResponseDto
        {
            name = result.name,
            sku = result.sku,
            price = result.price,
            stock = result.stock,
            category = result.category,
            createdAt = result.created_at.ToString()
        };
    }
}