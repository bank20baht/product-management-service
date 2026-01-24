using FluentValidation.TestHelper;
using Moq;
using ProductManangent.Command;
using ProductManangent.IRepository;
using ProductManangent.Validator;

namespace ProductManagementTest;

public class AddProductCommandValidatorTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly AddProductCommandValidator _validator;

    public AddProductCommandValidatorTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();

        // default: sku ไม่ซ้ำ
        _productRepositoryMock
            .Setup(x => x.IsDuplicateSkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _validator = new AddProductCommandValidator(_productRepositoryMock.Object);
    }

    private static AddProductCommand CreateValidCommand()
    {
        return new AddProductCommand
        (new ProductManangent.Dto.AddProductRequestBodyDto
        {
            name = "iPhone",
            price = 30000,
            stock = 10,
            sku = "SKU123",
            category = "Electronics"
        });
    }

    [Fact]
    public async Task Should_have_error_when_sku_length_less_than_3()
    {
        var command = CreateValidCommand();
        command.Body.sku = "AB";

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Body.sku)
              .WithErrorMessage("รหัสสินค้าต้องมีอย่างน้อย 3 ตัวอักษร");
    }

    [Fact]
    public async Task Should_have_error_when_sku_is_duplicate()
    {
        _productRepositoryMock
            .Setup(x => x.IsDuplicateSkuAsync("SKU123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = CreateValidCommand();

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Body.sku)
              .WithErrorMessage("SKU ซ้ำในระบบแล้ว");
    }

    [Fact]
    public async Task Should_not_have_error_when_sku_is_unique()
    {
        var command = CreateValidCommand();

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Body.sku);
    }

    [Fact]
    public async Task Should_be_valid_when_all_fields_are_correct()
    {
        var command = CreateValidCommand();

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}