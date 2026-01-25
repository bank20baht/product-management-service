using FluentValidation;
using ProductManangent.Command;
using ProductManangent.IRepository;
using Shared.CustomValidator;

namespace ProductManangent.Validator;

public class AddProductCommandValidator : AbstractValidator<AddProductCommand>
{
    private readonly IProductRepository _productRepository;
    public AddProductCommandValidator(IProductRepository productRepository)
    {
        _productRepository = productRepository;

        RuleFor(x => x.Body.name).ProducNameRule();
        RuleFor(x => x.Body.price).ProductPriceRule();
        RuleFor(x => x.Body.stock).ProductStockRule();
        RuleFor(x => x.Body.sku)
             .Must(x => x.Length >= 3)
             .WithMessage("รหัสสินค้าต้องมีอย่างน้อย 3 ตัวอักษร")
             .MustAsync(BeUniqueSku)
             .WithMessage("SKU ซ้ำในระบบแล้ว");
        RuleFor(x => x.Body.category).ProducCategoryRule();
    }

    private async Task<bool> BeUniqueSku(
       string sku,
       CancellationToken cancellationToken)
    {
        return !await _productRepository
            .IsDuplicateSkuAsync(sku, cancellationToken);
    }
}