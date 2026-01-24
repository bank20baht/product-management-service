
using Moq;
using ProductManangent.Dto;
using ProductManangent.IRepository;
using ProductManangent.Query;
using ProductManangent.QueryHandler;

namespace ProductManagementTest;

public class ListProductQueryHandlerTest
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly ListProductQueryHandler _handler;
    public ListProductQueryHandlerTest()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _handler = new ListProductQueryHandler(_mockProductRepository.Object);
    }

    [Fact]
    public async Task ShouldReturnListProductAll()
    {
        var request = new ListProductQuery(new ProductManangent.Dto.ListProductQueryParams
        {
            category = null
        });
        var entity = Seed.ListProductSeed();

        _mockProductRepository.Setup(repo => repo.ListProductAsync(It.IsAny<ListProductQueryParams>(), It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var result = await _handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
    }

}