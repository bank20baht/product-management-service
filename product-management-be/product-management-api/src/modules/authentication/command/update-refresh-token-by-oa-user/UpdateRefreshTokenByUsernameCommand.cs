using MediatR;
using ProductManangent.Entity;

namespace ProductManangent.Commands;

public record UpdateRefreshTokenByUsernameCommand(UserPermission AddUserPermissionModel) : IRequest<bool>;
