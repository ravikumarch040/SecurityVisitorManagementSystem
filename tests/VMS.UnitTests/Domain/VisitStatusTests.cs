using FluentAssertions;
using VMS.Domain.Enums;

namespace VMS.UnitTests.Domain;

public class VisitStatusTests
{
    [Fact]
    public void VisitStatus_HasAllExpectedValues()
    {
        var values = Enum.GetValues<VisitStatus>();
        values.Should().Contain(VisitStatus.Invited);
        values.Should().Contain(VisitStatus.PreRegistered);
        values.Should().Contain(VisitStatus.CheckedIn);
        values.Should().Contain(VisitStatus.CheckedOut);
        values.Should().Contain(VisitStatus.Cancelled);
        values.Should().Contain(VisitStatus.Denied);
        values.Should().Contain(VisitStatus.Overstayed);
    }
}
