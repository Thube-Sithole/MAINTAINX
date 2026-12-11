using MAINTAINX.Domain.Entities;
using MAINTAINX.Domain.Enums;

namespace MAINTAINX.UnitTests;

public class AssessmentFindingTests
{
    [Fact]
    public void Constructor_ShouldCreateFindingWithValidProperties()
    {
        var finding = new AssessmentFinding(
            "Bearing Vibration",
            FindingSeverity.Critical,
            6.8,
            "mm/s",
            "Vibration exceeds the illustrative critical threshold.");

        Assert.Equal("Bearing Vibration", finding.Sensor);
        Assert.Equal(FindingSeverity.Critical, finding.Severity);
        Assert.Equal(6.8, finding.Value);
        Assert.Equal("mm/s", finding.Unit);
        Assert.Contains("critical threshold", finding.Message);
    }

    [Fact]
    public void Constructor_ShouldTrimWhitespaceFromStringProperties()
    {
        var finding = new AssessmentFinding(
            " Bearing Vibration ",
            FindingSeverity.Warning,
            4.5,
            " mm/s ",
            " Vibration is elevated ");

        Assert.Equal("Bearing Vibration", finding.Sensor);
        Assert.Equal("mm/s", finding.Unit);
        Assert.Equal("Vibration is elevated", finding.Message);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptySensor()
    {
        Assert.Throws<ArgumentException>(() =>
            new AssessmentFinding("", FindingSeverity.Warning, 4.5, "mm/s", "Message"));
    }

    [Fact]
    public void Constructor_ShouldRejectNonFiniteValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AssessmentFinding("Vibration", FindingSeverity.Warning, double.NaN, "mm/s", "Message"));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AssessmentFinding("Vibration", FindingSeverity.Warning, double.PositiveInfinity, "mm/s", "Message"));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyUnit()
    {
        Assert.Throws<ArgumentException>(() =>
            new AssessmentFinding("Vibration", FindingSeverity.Warning, 4.5, "", "Message"));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyMessage()
    {
        Assert.Throws<ArgumentException>(() =>
            new AssessmentFinding("Vibration", FindingSeverity.Warning, 4.5, "mm/s", ""));
    }
}
