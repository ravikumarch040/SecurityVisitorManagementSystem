using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using QRCoder;
using VMS.Application.Common.Interfaces;

namespace VMS.Infrastructure.Services;

public class QrCodeService : IQrCodeService
{
    private readonly string _secretKey;

    public QrCodeService(IConfiguration configuration)
    {
        _secretKey = configuration["QrCode:Secret"] ?? "default-qr-secret-key-change-me";
    }

    public byte[] GenerateQrCode(string content)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(10);
    }

    public string GenerateVisitQrContent(Guid visitId)
    {
        var signature = ComputeHmac(visitId.ToString());
        return $"{visitId}|{signature}";
    }

    public bool ValidateVisitQrContent(string qrContent, out Guid visitId)
    {
        visitId = Guid.Empty;
        var parts = qrContent.Split('|');
        if (parts.Length != 2) return false;
        if (!Guid.TryParse(parts[0], out visitId)) return false;

        var expectedSignature = ComputeHmac(parts[0]);
        return parts[1] == expectedSignature;
    }

    private string ComputeHmac(string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash);
    }
}
