using MediatR;
using ProductManangent.Command;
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
            var response = await mediator.Send(new AddProductCommand(body), cancellationToken);
            return TypedResults.Created("", response);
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