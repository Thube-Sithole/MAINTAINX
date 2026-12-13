
using MAINTAINX.Domain.Entities;
using MAINTAINX.Domain.Enums;

namespace MAINTAINX.UnitTests;

public class HealthAssessmentTests
{
    private static HealthAssessment CreateAssessment()
    {
        return new HealthAssessment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "rule_based",
            ConditionStatus.Normal,
            "No intervention required.");
    }

    [Fact]
    public void Constructor_ShouldCreateAssessmentWithValidProperties()
    {
        var assessment = CreateAssessment();

        Assert.NotEqual(Guid.Empty, assessment.Id);
        Assert.NotEqual(Guid.Empty, assessment.EquipmentId);
        Assert.NotEqual(Guid.Empty, assessment.ComponentId);
        Assert.Equal("rule_based", assessment.AssessmentType);
        Assert.Equal(ConditionStatus.Normal, assessment.OverallCondition);
        Assert.Equal("No intervention required.", assessment.Recommendation);
    }

    [Fact]
    public void Constructor_ShouldInitializeEmptyFindingsCollection()
    {
        var assessment = CreateAssessment();

        Assert.Empty(assessment.Findings);
        Assert.Equal(0, assessment.FindingCount);
    }

    [Fact]
    public void Constructor_ShouldTrimAssessmentTypeAndRecommendation()
    {
        var assessment = new HealthAssessment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            " rule_based ",
            ConditionStatus.Warning,
            " Inspect bearing ");

        Assert.Equal("rule_based", assessment.AssessmentType);
        Assert.Equal("Inspect bearing", assessment.Recommendation);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyEquipmentId()
    {
        Assert.Throws<ArgumentException>(() =>
            new HealthAssessment(
                Guid.Empty,
                Guid.NewGuid(),
                "rule_based",
                ConditionStatus.Normal,
                "No intervention required."));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyComponentId()
    {
        Assert.Throws<ArgumentException>(() =>
            new HealthAssessment(
                Guid.NewGuid(),
                Guid.Empty,
                "rule_based",
                ConditionStatus.Normal,
                "No intervention required."));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyAssessmentType()
    {
        Assert.Throws<ArgumentException>(() =>
            new HealthAssessment(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "",
                ConditionStatus.Normal,
                "No intervention required."));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyRecommendation()
    {
        Assert.Throws<ArgumentException>(() =>
            new HealthAssessment(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "rule_based",
                ConditionStatus.Normal,
                ""));
    }

    [Fact]
    public void Constructor_ShouldRejectUndefinedConditionStatus()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new HealthAssessment(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "rule_based",
                (ConditionStatus)999,
                "No intervention required."));
    }

    [Fact]
    public void AddFinding_ShouldIncreaseFindingCount()
    {
        var assessment = CreateAssessment();

        var finding = new AssessmentFinding(
            "Bearing Vibration",
            FindingSeverity.Critical,
            6.8,
            "mm/s",
            "Elevated vibration detected.");

        assessment.AddFinding(finding);

        Assert.Equal(1, assessment.FindingCount);
        Assert.Single(assessment.Findings);
    }

    [Fact]
    public void AddFinding_ShouldRejectNullFinding()
    {
        var assessment = CreateAssessment();

        Assert.Throws<ArgumentNullException>(() =>
            assessment.AddFinding(null!));
    }

    // Assessment lifecycle tests

    [Fact]
    public void Constructor_ShouldCreateAssessmentInDraftStatus()
    {
        var assessment = CreateAssessment();

        Assert.Equal(AssessmentStatus.Draft, assessment.Status);
    }

    [Fact]
    public void Finalize_ShouldChangeStatusToFinalized()
    {
        var assessment = CreateAssessment();

        assessment.FinalizeAssessment();

        Assert.Equal(AssessmentStatus.Finalized, assessment.Status);
    }

    [Fact]
    public void AddFinding_ShouldAllowFindingBeforeFinalization()
    {
        var assessment = CreateAssessment();

        var finding = new AssessmentFinding(
            "Bearing Vibration",
            FindingSeverity.Warning,
            4.5,
            "mm/s",
            "Vibration is elevated.");

        assessment.AddFinding(finding);

        Assert.Single(assessment.Findings);
    }

    [Fact]
    public void AddFinding_ShouldRejectFindingAfterFinalization()
    {
        var assessment = CreateAssessment();

        assessment.FinalizeAssessment();

        var finding = new AssessmentFinding(
            "Bearing Vibration",
            FindingSeverity.Critical,
            6.8,
            "mm/s",
            "Critical vibration detected.");

        Assert.Throws<InvalidOperationException>(() =>
            assessment.AddFinding(finding));
    }

    [Fact]
    public void Finalize_ShouldRejectRepeatedFinalization()
    {
        var assessment = CreateAssessment();

        assessment.FinalizeAssessment();

        Assert.Throws<InvalidOperationException>(() =>
            assessment.FinalizeAssessment());
    }
}
