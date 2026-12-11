using MAINTAINX.Domain.Entities;
using MAINTAINX.Domain.Enums;

namespace MAINTAINX.UnitTests;

public class EquipmentTests
{
    [Fact]
    public void Constructor_ShouldCreateEquipmentWithValidProperties()
    {
        var equipment = new Equipment(
            "MX-CR-001",
            "Cone Crusher",
            "cone_crusher",
            "Johannesburg");

        Assert.NotEqual(Guid.Empty, equipment.Id);
        Assert.Equal("MX-CR-001", equipment.EquipmentCode);
        Assert.Equal("Cone Crusher", equipment.Name);
        Assert.Equal("cone_crusher", equipment.EquipmentType);
        Assert.Equal("Johannesburg", equipment.Site);
        Assert.Equal(EquipmentStatus.Operational, equipment.Status);
    }

    [Fact]
    public void Constructor_ShouldTrimWhitespaceFromStringProperties()
    {
        var equipment = new Equipment(
            " MX-CR-001 ",
            " Cone Crusher ",
            " cone_crusher ",
            " Johannesburg ");

        Assert.Equal("MX-CR-001", equipment.EquipmentCode);
        Assert.Equal("Cone Crusher", equipment.Name);
        Assert.Equal("cone_crusher", equipment.EquipmentType);
        Assert.Equal("Johannesburg", equipment.Site);
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenEquipmentCodeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Equipment("", "Cone Crusher", "cone_crusher", "Johannesburg"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenNameIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Equipment("MX-CR-001", "", "cone_crusher", "Johannesburg"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenEquipmentTypeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Equipment("MX-CR-001", "Cone Crusher", "", "Johannesburg"));
    }

    [Fact]
    public void Constructor_ShouldThrowExceptionWhenSiteIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Equipment("MX-CR-001", "Cone Crusher", "cone_crusher", ""));
    }

    [Fact]
    public void UpdateStatus_ShouldChangeEquipmentStatus()
    {
        var equipment = new Equipment(
            "MX-CR-001",
            "Cone Crusher",
            "cone_crusher",
            "Johannesburg");

        equipment.UpdateStatus(EquipmentStatus.UnderMaintenance);

        Assert.Equal(EquipmentStatus.UnderMaintenance, equipment.Status);
    }
}
