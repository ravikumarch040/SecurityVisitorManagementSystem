using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result>
{
    private readonly UserManager<AppUser> _userManager;

    public ConfirmEmailCommandHandler(UserManager<AppUser> userManager) => _userManager = userManager;

    public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
            return Result.Failure("Invalid confirmation request.");

        var r = await _userManager.ConfirmEmailAsync(user, request.Token);
        return r.Succeeded
            ? Result.Success()
            : Result.Failure(r.Errors.FirstOrDefault()?.Description ?? "Email confirmation failed.");
    }
}
