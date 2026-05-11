using FluentAssertions;
using Microsoft.Extensions.Configuration;
using VMS.Infrastructure.Services;

namespace VMS.UnitTests.Infrastructure;

public class QrCodeServiceTests
{
    private readonly QrCodeService _service;

    public QrCodeServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrCode:Secret"] = "test-secret-key-for-unit-tests"
            })
            .Build();

        _service = new QrCodeService(config);
    }

    [Fact]
    public void GenerateVisitQrContent_ReturnsValidFormat()
    {
        var visitId = Guid.NewGuid();
        var content = _service.GenerateVisitQrContent(visitId);

        content.Should().Contain(visitId.ToString());
        content.Should().Contain("|");
    }

    [Fact]
    public void ValidateVisitQrContent_WithValidContent_ReturnsTrue()
    {
        var visitId = Guid.NewGuid();
        var content = _service.GenerateVisitQrContent(visitId);

        var isValid = _service.ValidateVisitQrContent(content, out var parsedId);

        isValid.Should().BeTrue();
        parsedId.Should().Be(visitId);
    }

    [Fact]
    public void ValidateVisitQrContent_WithTamperedContent_ReturnsFalse()
    {
        var content = $"{Guid.NewGuid()}|tampered-signature";

        var isValid = _service.ValidateVisitQrContent(content, out _);

        isValid.Should().BeFalse();
    }

    [Fact]
    public void GenerateQrCode_ReturnsNonEmptyPngBytes()
    {
        var qrBytes = _service.GenerateQrCode("test-content");

        qrBytes.Should().NotBeNull();
        qrBytes.Length.Should().BeGreaterThan(0);
    }
}
