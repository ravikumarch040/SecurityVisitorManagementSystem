using FluentAssertions;
using VMS.SharedKernel;

namespace VMS.UnitTests.SharedKernel;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsIsSuccessTrue()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_ReturnsIsFailureTrue()
    {
        var result = Result.Failure("Something went wrong");
        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Something went wrong");
    }

    [Fact]
    public void SuccessT_ReturnsValueAndIsSuccess()
    {
        var result = Result.Success("hello");
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void FailureT_ReturnsErrorAndNoValue()
    {
        var result = Result.Failure<string>("error");
        result.IsFailure.Should().BeTrue();
        result.Value.Should().BeNull();
        result.Error.Should().Be("error");
    }
}
