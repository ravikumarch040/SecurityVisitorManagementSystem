namespace VMS.Application.DTOs.Visits;

public record WalkInCheckInRequest(
    string VisitorFirstName,
    string VisitorLastName,
    string? VisitorEmail,
    string? VisitorPhone,
    string? VisitorCompany,
    Guid LocationId,
    Guid VisitorTypeId,
    Guid? EntryPointId,
    string? HostUserId,
    string? Purpose);
