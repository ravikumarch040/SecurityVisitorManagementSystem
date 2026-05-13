using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

/// <summary>Triggers a password reset email when SMTP is configured (stub until mail templates are wired).</summary>
public record ForgotPasswordCommand(string Email) : IRequest<Result>;
