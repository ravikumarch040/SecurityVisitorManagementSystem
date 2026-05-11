using MediatR;
using Microsoft.AspNetCore.Identity;
using VMS.Application.DTOs.Users;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly UserManager<AppUser> _userManager;

    public CreateUserCommandHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            return Result.Failure<UserDto>("A user with this email already exists.");

        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Department = request.Department,
            JobTitle = request.JobTitle,
            TenantId = request.TenantId,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return Result.Failure<UserDto>(string.Join("; ", result.Errors.Select(e => e.Description)));

        if (request.Roles.Any())
            await _userManager.AddToRolesAsync(user, request.Roles);

        var roles = await _userManager.GetRolesAsync(user);

        return Result.Success(new UserDto(
            user.Id, user.Email!, user.FirstName, user.LastName,
            user.FullName, user.Department, user.JobTitle,
            user.IsActive, roles, user.CreatedAt));
    }
}
