using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Auth;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public class ExchangeRefreshTokenCommandHandler : IRequestHandler<ExchangeRefreshTokenCommand, Result<AuthResponse>>
{
    private readonly IAppDbContext _db;
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;

    public ExchangeRefreshTokenCommandHandler(IAppDbContext db, UserManager<AppUser> userManager, ITokenService tokenService)
    {
        _db = db;
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResponse>> Handle(ExchangeRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var hash = HashRefresh(request.RefreshToken);
        var existing = await _db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);

        if (existing == null || existing.RevokedAt != null || existing.ExpiresAt < DateTimeOffset.UtcNow)
            return Result.Failure<AuthResponse>("Invalid or expired refresh token.");

        var user = existing.User;
        if (!user.IsActive)
            return Result.Failure<AuthResponse>("Account is disabled.");

        existing.RevokedAt = DateTimeOffset.UtcNow;

        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var roles = await _userManager.GetRolesAsync(user);

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashRefresh(refreshToken),
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(14)
        });

        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success(new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddHours(1),
            user.Id,
            user.Email!,
            user.FullName,
            roles));
    }

    private static string HashRefresh(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
