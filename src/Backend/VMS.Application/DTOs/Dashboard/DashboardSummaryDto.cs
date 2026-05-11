namespace VMS.Application.DTOs.Dashboard;

public record DashboardSummaryDto(
    int CurrentOnSite,
    int ExpectedToday,
    int CheckedInToday,
    int CheckedOutToday,
    int ActiveAlerts,
    int PendingDeliveries);
