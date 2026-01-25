using MediatR;
using ProductManangent.Entity;

namespace ProductManangent.Query;

public record GetUserPermissionByUsernameQuery(string OaUsername) : IRequest<UserPermission?>;