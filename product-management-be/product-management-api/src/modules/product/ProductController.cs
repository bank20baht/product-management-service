using MediatR;
using ProductManangent.Dto;
using ProductManangent.Query;
using Shared.Extensions;

namespace ProductManangent.Controller;

public static class ProductController
{
    public static void UseProductController(this IEndpointRouteBuilder routes)
    {
        var productRoutes = routes.MapGroup("/api/products");

        productRoutes.MapPostWithCommonResponses("", async (AddProductRequestBodyDto body, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var mockResponse = new AddProductRequestResponseDto
            {
                name = "ข้าวผัด",
                sku = "FOOD001",
                price = 45,
                stock = 20,
                category = "อาหาร"
            };
            return TypedResults.Created("", mockResponse);
        });

        productRoutes.MapListWithCommonResponses("", async (
            [AsParameters] ListProductQueryParams parameters,
            IMediator mediator,
            CancellationToken cancellationToken
        ) =>
        {
            var response = await mediator.Send(new ListProductQuery(parameters), cancellationToken);
            return TypedResults.Ok(response);
        });
    }
}