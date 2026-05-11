using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Admin;

public record ConfigExportDto(
    string TenantName,
    List<LocationConfigExportDto> Locations);

public record LocationConfigExportDto(
    Guid Id,
    string Name,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? ZipCode,
    string? PhoneNumber,
    string? TimeZone,
    string? DefaultLanguage,
    List<VisitorTypeConfigExportDto> VisitorTypes);

public record VisitorTypeConfigExportDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    int SortOrder,
    List<WorkflowStepConfigExportDto> WorkflowSteps);

public record WorkflowStepConfigExportDto(
    Guid Id,
    WorkflowStepType StepType,
    string Name,
    string? Description,
    int SortOrder,
    bool IsRequired,
    string? Configuration);
