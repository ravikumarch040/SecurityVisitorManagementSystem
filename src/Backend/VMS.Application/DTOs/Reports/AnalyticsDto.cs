namespace VMS.Application.DTOs.Reports;

public record AnalyticsDto(
    int TotalVisitsThisMonth,
    int TotalVisitsLastMonth,
    double AverageVisitDurationMinutes,
    Dictionary<string, int> VisitsByType,
    Dictionary<string, int> VisitsByDay,
    List<TopHostDto> TopHosts);

public record TopHostDto(string HostName, int VisitCount);
