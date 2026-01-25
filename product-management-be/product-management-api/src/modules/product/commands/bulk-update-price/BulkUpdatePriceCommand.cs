using MediatR;
using ProductManangent.Dto;

public record BulkUpdatePriceCommand(List<UpdateProductPriceRequestBodyDto> Body) : IRequest<int>;