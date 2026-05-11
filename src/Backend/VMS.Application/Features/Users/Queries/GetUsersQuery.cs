using MediatR;
using VMS.Application.DTOs.Users;

namespace VMS.Application.Features.Users.Queries;

public record GetUsersQuery(Guid TenantId) : IRequest<List<UserDto>>;
