using MAINTAINX.Domain.Entities;
using MAINTAINX.Domain.Enums;

namespace MAINTAINX.UnitTests;

public class ComponentTests
{
    [Fact]
    public void Constructor_ShouldCreateComponentWithValidProperties()
    {
        var equipmentId = Guid.NewGuid();

        var component = new Component(
            equipmentId,
            "MX-CR-001-CB-001",
            "Countershaft Bearing",
            "bearing",
            "Drive assembly");

        Assert.NotEqual(Guid.Empty, component.Id);
        Assert.Equal(equipmentId, component.EquipmentId);
        Assert.Equal("MX-CR-001-CB-001", component.ComponentCode);
        Assert.Equal("Countershaft Bearing", component.Name);
        Assert.Equal("bearing", component.ComponentType);
        Assert.Equal("Drive assembly", component.Location);
        Assert.Equal(EquipmentStatus.Operational, component.Status);
    }

    [Fact]
    public void Constructor_ShouldTrimWhitespaceFromStringProperties()
    {
        var component = new Component(
            Guid.NewGuid(),
            " MX-CR-001-CB-001 ",
            " Countershaft Bearing ",
            " bearing ",
            " Drive assembly ");

        Assert.Equal("MX-CR-001-CB-001", component.ComponentCode);
        Assert.Equal("Countershaft Bearing", component.Name);
        Assert.Equal("bearing", component.ComponentType);
        Assert.Equal("Drive assembly", component.Location);
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenEquipmentIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Component(
                Guid.Empty,
                "MX-CR-001-CB-001",
                "Countershaft Bearing",
                "bearing"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenComponentCodeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Component(
                Guid.NewGuid(),
                "",
                "Countershaft Bearing",
                "bearing"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenNameIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Component(
                Guid.NewGuid(),
                "MX-CR-001-CB-001",
                "",
                "bearing"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenComponentTypeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Component(
                Guid.NewGuid(),
                "MX-CR-001-CB-001",
                "Countershaft Bearing",
                ""));
    }

    [Fact]
    public void Constructor_ShouldAllowOptionalLocationToBeNull()
    {
        var component = new Component(
            Guid.NewGuid(),
            "MX-CR-001-CB-001",
            "Countershaft Bearing",
            "bearing");

        Assert.Null(component.Location);
    }

    [Fact]
    public void UpdateStatus_ShouldChangeComponentStatus()
    {
        var component = new Component(
            Guid.NewGuid(),
            "MX-CR-001-CB-001",
            "Countershaft Bearing",
            "bearing");

        component.UpdateStatus(EquipmentStatus.UnderMaintenance);

        Assert.Equal(EquipmentStatus.UnderMaintenance, component.Status);
    }
}
