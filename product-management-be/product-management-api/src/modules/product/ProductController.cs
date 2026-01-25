using System.Collections.Concurrent;
using MediatR;
using ProductManangent.Command;
using ProductManangent.Dto;
using ProductManangent.Query;
using Shared.Extensions;
using static ProductManangent.Configuration.JwtTokenConfiguration;

namespace ProductManangent.Controller;

public static class ProductController
{
    public static void UseProductController(this IEndpointRouteBuilder routes)
    {
        var productRoutes = routes.MapGroup("/api/products").WithTags("[API] Product Management");

        var semaphores = new ConcurrentDictionary<string, SemaphoreSlim>();

        productRoutes.MapPostWithCommonResponses("", async (AddProductRequestBodyDto body, IMediator mediator, SseEventBus bus, CancellationToken cancellationToken) =>
        {
            var response = await mediator.Send(new AddProductCommand(body), cancellationToken);
            await bus.PublishAsync($"item-added{body.sku}");
            return TypedResults.Created("", response);
        }).RequireAuthorization(FunctionRequire.VIEW_PRODUCT);

        productRoutes.MapListWithCommonResponses("", async (
            [AsParameters] ListProductQueryParams parameters,
            IMediator mediator,
            CancellationToken cancellationToken
        ) =>
        {
            var response = await mediator.Send(new ListProductQuery(parameters), cancellationToken);
            return TypedResults.Ok(response);
        }).RequireAuthorization(FunctionRequire.ADD_PRODUCT);

        productRoutes.MapPostWithCommonResponses("sell", async (SellProductRequestBodyDto body, IMediator mediator, SseEventBus bus, CancellationToken cancellationToken) =>
        {
            var semaphore = semaphores.GetOrAdd(body.sku, new SemaphoreSlim(1, 1));
            await semaphore.WaitAsync();
            try
            {
                var response = await mediator.Send(new SellProductCommand(body), cancellationToken);
                return TypedResults.Ok(response);
            }
            catch
            {
                throw;
            }
            finally
            {
                await bus.PublishAsync($"item-sell{body.sku}");
                semaphore.Release();
            }

        }).RequireAuthorization(FunctionRequire.SELL_PRODUCT);

        productRoutes.MapListWithCommonResponses("search", async ([AsParameters] SearchProductQueryParams parameters, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var response = await mediator.Send(new SearchProductQuery(parameters), cancellationToken);
            return TypedResults.Ok(response);
        }).RequireAuthorization(FunctionRequire.VIEW_PRODUCT);

        productRoutes.MapPutWithCommonResponses("bulk-price-update", async (List<UpdateProductPriceRequestBodyDto> body, IMediator mediator, SseEventBus bus, CancellationToken cancellationToken) =>
        {
            var response = await mediator.Send(new BulkUpdatePriceCommand(body), cancellationToken);
            await bus.PublishAsync($"item-update-price");
            return TypedResults.Ok(response);
        }).RequireAuthorization(FunctionRequire.ADD_PRODUCT);
    }
}