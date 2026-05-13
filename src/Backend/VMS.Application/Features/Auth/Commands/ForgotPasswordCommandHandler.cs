using MediatR;
using Microsoft.AspNetCore.Identity;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _email;

    public ForgotPasswordCommandHandler(UserManager<AppUser> userManager, IEmailService email)
    {
        _userManager = userManager;
        _email = email;
    }

    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is { Email: not null })
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            // Production: send templated link; integration tests use no-op email.
            var body = $"Password reset requested. Token (dev only): {token}";
            try
            {
                await _email.SendEmailAsync(user.Email, "Password reset", body, cancellationToken);
            }
            catch
            {
                // never fail the endpoint — avoids user enumeration via timing
            }
        }

        return Result.Success();
    }
}
