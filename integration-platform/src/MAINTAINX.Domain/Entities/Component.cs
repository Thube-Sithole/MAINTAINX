using MAINTAINX.Domain.Enums;

namespace MAINTAINX.Domain.Entities;

public class Component
{
    public Guid Id { get; private set; }

    public Guid EquipmentId { get; private set; }

    public string ComponentCode { get; private set; }

    public string Name { get; private set; }

    public string ComponentType { get; private set; }

    public string? Location { get; private set; }

    public EquipmentStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public Component(
        Guid equipmentId,
        string componentCode,
        string name,
        string componentType,
        string? location = null)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException(
                "Equipment ID is required.",
                nameof(equipmentId));

        if (string.IsNullOrWhiteSpace(componentCode))
            throw new ArgumentException(
                "Component code is required.",
                nameof(componentCode));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Component name is required.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(componentType))
            throw new ArgumentException(
                "Component type is required.",
                nameof(componentType));

        Id = Guid.NewGuid();
        EquipmentId = equipmentId;
        ComponentCode = componentCode.Trim();
        Name = name.Trim();
        ComponentType = componentType.Trim();
        Location = string.IsNullOrWhiteSpace(location)
    ? null
    : location.Trim();

        Status = EquipmentStatus.Operational;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateStatus(EquipmentStatus newStatus)
    {
        Status = newStatus;
    }
}