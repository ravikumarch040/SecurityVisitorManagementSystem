namespace VMS.Application.DTOs.Visits;

public record CreateVisitInvitationRequest(
    string VisitorFirstName,
    string VisitorLastName,
    string? VisitorEmail,
    string? VisitorPhone,
    string? VisitorCompany,
    Guid LocationId,
    Guid VisitorTypeId,
    string? Purpose,
    DateTime ExpectedArrival,
    DateTime? ExpectedDeparture);
