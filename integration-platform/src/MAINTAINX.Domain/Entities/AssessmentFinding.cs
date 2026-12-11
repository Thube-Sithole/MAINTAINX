using MAINTAINX.Domain.Enums;

namespace MAINTAINX.Domain.Entities;

public class AssessmentFinding
{
    public string Sensor { get; private set; }

    public FindingSeverity Severity { get; private set; }

    public double Value { get; private set; }

    public string Unit { get; private set; }

    public string Message { get; private set; }

    public AssessmentFinding(
        string sensor,
        FindingSeverity severity,
        double value,
        string unit,
        string message)
    {
        if (string.IsNullOrWhiteSpace(sensor))
            throw new ArgumentException(
                "Sensor is required.",
                nameof(sensor));

        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Finding value must be finite.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException(
                "Unit is required.",
                nameof(unit));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException(
                "Finding message is required.",
                nameof(message));

        Sensor = sensor.Trim();
        Severity = severity;
        Value = value;
        Unit = unit.Trim();
        Message = message.Trim();
    }
}
