using MediatR;
using Microsoft.AspNetCore.Identity;
using VMS.Application.DTOs.Users;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Users.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly UserManager<AppUser> _userManager;

    public UpdateUserCommandHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
            return Result.Failure<UserDto>("User not found.");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Department = request.Department;
        user.JobTitle = request.JobTitle;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(request.Roles).ToList();
        var rolesToAdd = request.Roles.Except(currentRoles).ToList();

        if (rolesToRemove.Any()) await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        if (rolesToAdd.Any()) await _userManager.AddToRolesAsync(user, rolesToAdd);

        var roles = await _userManager.GetRolesAsync(user);

        return Result.Success(new UserDto(
            user.Id, user.Email!, user.FirstName, user.LastName,
            user.FullName, user.Department, user.JobTitle,
            user.IsActive, roles, user.CreatedAt));
    }
}
