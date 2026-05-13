using FluentValidation;
using VMS.Application.Features.Auth.Commands;

namespace VMS.Application.Features.Auth.Validators;

public class ExchangeRefreshTokenCommandValidator : AbstractValidator<ExchangeRefreshTokenCommand>
{
    public ExchangeRefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
