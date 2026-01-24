using MediatR;
using ProductManangent.Dto;

namespace ProductManangent.Command;

public record SellProductCommand(SellProductRequestBodyDto Body) : IRequest<ProductRequestResponseDto>;