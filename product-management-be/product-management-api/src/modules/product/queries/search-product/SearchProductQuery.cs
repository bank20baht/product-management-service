using MediatR;
using ProductManangent.Dto;

namespace ProductManangent.Query;

public record SearchProductQuery(SearchProductQueryParams Params) : IRequest<List<ProductRequestResponseDto>>;