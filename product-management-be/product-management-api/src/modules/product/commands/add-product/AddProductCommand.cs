using MediatR;
using ProductManangent.Dto;
using ProductManangent.Entity;

namespace ProductManangent.Command;

public record AddProductCommand(AddProductRequestBodyDto Body) : IRequest<AddProductResponseBodyDto>;