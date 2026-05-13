namespace VMS.Application.DTOs.Auth;

public sealed class ForgotPasswordRequest
{
    public string Email { get; set; } = "";
}

public sealed class LogoutRequest
{
    public string RefreshToken { get; set; } = "";
}

public sealed class ConfirmEmailRequest
{
    public string UserId { get; set; } = "";
    public string Token { get; set; } = "";
}
