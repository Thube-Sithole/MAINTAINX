
using MAINTAINX.Domain.Enums;

namespace MAINTAINX.Domain.Entities;

public class HealthAssessment
{
    private readonly List<AssessmentFinding> _findings = [];

    public Guid Id { get; private set; }
    public Guid EquipmentId { get; private set; }
    public Guid ComponentId { get; private set; }
    public string AssessmentType { get; private set; }
    public ConditionStatus OverallCondition { get; private set; }

    public AssessmentStatus Status { get; private set; }

    public IReadOnlyCollection<AssessmentFinding> Findings =>
        _findings.AsReadOnly();

    public int FindingCount => _findings.Count;

    public string Recommendation { get; private set; }
    public DateTimeOffset AssessedAt { get; private set; }

    public HealthAssessment(
        Guid equipmentId,
        Guid componentId,
        string assessmentType,
        ConditionStatus overallCondition,
        string recommendation,
        DateTimeOffset? assessedAt = null)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException(
                "Equipment ID is required.", nameof(equipmentId));

        if (componentId == Guid.Empty)
            throw new ArgumentException(
                "Component ID is required.", nameof(componentId));

        if (string.IsNullOrWhiteSpace(assessmentType))
            throw new ArgumentException(
                "Assessment type is required.", nameof(assessmentType));

        if (!Enum.IsDefined(overallCondition))
            throw new ArgumentOutOfRangeException(
                nameof(overallCondition), "Overall condition is invalid.");

        if (string.IsNullOrWhiteSpace(recommendation))
            throw new ArgumentException(
                "Recommendation is required.", nameof(recommendation));

        Id = Guid.NewGuid();
        EquipmentId = equipmentId;
        ComponentId = componentId;
        AssessmentType = assessmentType.Trim();
        OverallCondition = overallCondition;
        Recommendation = recommendation.Trim();
        AssessedAt = assessedAt ?? DateTimeOffset.UtcNow;

        Status = AssessmentStatus.Draft;
    }

    public void AddFinding(AssessmentFinding finding)
    {
        ArgumentNullException.ThrowIfNull(finding);

        EnsureDraft();

        _findings.Add(finding);
    }

    public void FinalizeAssessment()
    {
        EnsureDraft();

        Status = AssessmentStatus.Finalized;
    }

    private void EnsureDraft()
    {
        if (Status != AssessmentStatus.Draft)
        {
            throw new InvalidOperationException(
                "A finalized assessment cannot be modified.");
        }
    }
}
