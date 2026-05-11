namespace VMS.Application.DTOs.Security;

public record CreateWatchlistEntryRequest(
    string FullName, string? Email, string? Phone, string? IdNumber,
    string? Company, string Reason, string? Notes, bool IsBlocked, DateTime? ExpiresAt);
