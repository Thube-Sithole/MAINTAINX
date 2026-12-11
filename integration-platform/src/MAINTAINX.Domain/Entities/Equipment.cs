using MAINTAINX.Domain.Enums;

namespace MAINTAINX.Domain.Entities;

public class Equipment
{
    public Guid Id { get; private set; }

    public string EquipmentCode { get; private set; }

    public string Name { get; private set; }

    public string EquipmentType { get; private set; }

    public string? Manufacturer { get; private set; }

    public string? Model { get; private set; }

    public string Site { get; private set; }

    public string? Description { get; private set; }

    public EquipmentStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public Equipment(
        string equipmentCode,
        string name,
        string equipmentType,
        string site,
        string? manufacturer = null,
        string? model = null,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(equipmentCode))
            throw new ArgumentException(
                "Equipment code is required.",
                nameof(equipmentCode));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Equipment name is required.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(equipmentType))
            throw new ArgumentException(
                "Equipment type is required.",
                nameof(equipmentType));

        if (string.IsNullOrWhiteSpace(site))
            throw new ArgumentException(
                "Equipment site is required.",
                nameof(site));

        Id = Guid.NewGuid();
        EquipmentCode = equipmentCode.Trim();
        Name = name.Trim();
        EquipmentType = equipmentType.Trim();
        Site = site.Trim();
        Manufacturer = manufacturer;
        Model = model;
        Description = description;

        Status = EquipmentStatus.Operational;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateStatus(EquipmentStatus newStatus)
    {
        Status = newStatus;
    }
}