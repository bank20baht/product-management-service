using FluentValidation;
using ProductManangent.Command;
using ProductManangent.Dto;
using ProductManangent.IRepository;
using Shared.CustomValidator;

namespace ProductManangent.Validator;

public class SellProductCommandValidator : AbstractValidator<SellProductCommand>
{
    private readonly IProductRepository _productRepository;
    public SellProductCommandValidator(IProductRepository productRepository)
    {
        _productRepository = productRepository;

        RuleFor(x => x.Body.sku).Must(x => x.Length > 3)
             .WithMessage("รหัสสินค้าต้องมีอย่างน้อย 3 ตัวอักษร")
             .MustAsync(BeExistingSku)
             .WithMessage("ไม่มี SKU นี้ในระบบ");
        RuleFor(x => x.Body.quantity).ProductStockRule();
    }

    private async Task<bool> BeExistingSku(
        string sku,
        CancellationToken cancellationToken)
    {
        return await _productRepository
            .IsDuplicateSkuAsync(sku, cancellationToken);
    }
}