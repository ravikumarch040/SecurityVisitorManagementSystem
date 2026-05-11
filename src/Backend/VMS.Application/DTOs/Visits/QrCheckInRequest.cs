namespace VMS.Application.DTOs.Visits;

public record QrCheckInRequest(
    string QrContent,
    Guid? EntryPointId);
