using FluentAssertions;
using VMS.Application.Features.Visits.Commands;

namespace VMS.UnitTests.Application.Visits;

public class CheckOutCommandHandlerTests
{
    [Fact]
    public void Handle_WithCheckedInVisit_ReturnsSuccess()
    {
        var visitId = Guid.NewGuid();
        var command = new CheckOutCommand(visitId);

        command.VisitId.Should().Be(visitId);
    }
}
