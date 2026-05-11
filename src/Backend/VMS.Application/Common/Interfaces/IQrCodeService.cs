namespace VMS.Application.Common.Interfaces;

public interface IQrCodeService
{
    byte[] GenerateQrCode(string content);
    string GenerateVisitQrContent(Guid visitId);
    bool ValidateVisitQrContent(string qrContent, out Guid visitId);
}
