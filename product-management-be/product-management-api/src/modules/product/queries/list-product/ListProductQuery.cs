using MediatR;
using ProductManangent.Dto;
using ProductManangent.Entity;

namespace ProductManangent.Query;

public record ListProductQuery(ListProductQueryParams Params) : IRequest<List<ProductRequestResponseDto>>;
