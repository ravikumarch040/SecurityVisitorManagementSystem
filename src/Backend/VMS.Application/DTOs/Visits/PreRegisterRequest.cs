namespace VMS.Application.DTOs.Visits;

public record PreRegisterRequest(
    string? VisitorPhone,
    string? VisitorCompany,
    string? CustomFieldValues);
