using Moq;
using ProductManangent.Command;
using ProductManangent.IRepository;
using ProductManangent.Validator;

namespace ProductManagementTest;

public class SellProductCommandHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly SellProductCommandValidator _validator;

    public SellProductCommandHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();

        // default: sku ไม่ซ้ำ
        _productRepositoryMock
            .Setup(x => x.IsDuplicateSkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _validator = new SellProductCommandValidator(_productRepositoryMock.Object);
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


}