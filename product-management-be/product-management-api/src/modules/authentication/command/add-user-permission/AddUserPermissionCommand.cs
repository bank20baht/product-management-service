using MediatR;
using ProductManangent.Entity;

namespace ProductManangent.Commands;

public record AddUserPermissionCommand(UserPermission AddUserPermissionModel) : IRequest<bool>;