using Xunit;
using MedicaidEligibility.Core.Configuration;

namespace MedicaidEligibility.Tests;

/// <summary>
/// Tests for California (Medi-Cal) state configuration.
/// </summary>
public class CaliforniaConfigurationTests
{
    [Fact]
    public void GetCaliforniaConfiguration_ShouldHaveCorrectStateCode()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.Equal("CA", config.StateCode);
    }

    [Fact]
    public void GetCaliforniaConfiguration_AdultThreshold_ShouldBe138Percent()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.True(config.MedicaidThresholds.ContainsKey("Adult Group Category"));
        Assert.Equal(138, config.MedicaidThresholds["Adult Group Category"].Threshold);
    }

    [Fact]
    public void GetCaliforniaConfiguration_PregnancyThreshold_ShouldBe213Percent()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.True(config.MedicaidThresholds.ContainsKey("Pregnancy Category"));
        Assert.Equal(213, config.MedicaidThresholds["Pregnancy Category"].Threshold);
    }

    [Fact]
    public void GetCaliforniaConfiguration_ChildThreshold_ShouldBe266Percent()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.True(config.MedicaidThresholds.ContainsKey("Child Category"));
        var childThreshold = config.MedicaidThresholds["Child Category"];
        Assert.NotNull(childThreshold.AgeThresholds);
        Assert.Single(childThreshold.AgeThresholds);
        Assert.Equal(266, childThreshold.AgeThresholds[0].Threshold);
        Assert.Equal(0, childThreshold.AgeThresholds[0].Minimum);
        Assert.Equal(19, childThreshold.AgeThresholds[0].Maximum);
    }

    [Fact]
    public void GetCaliforniaConfiguration_ShouldHaveAdultGroupEnabled()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.Equal("Y", config.OptionAdultGroup);
    }

    [Fact]
    public void GetCaliforniaConfiguration_ShouldHaveYoungAdultsEnabled()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.Equal("Y", config.OptionYoungAdults);
        Assert.Equal(26, config.YoungAdultAgeThreshold);
    }

    [Fact]
    public void GetCaliforniaConfiguration_ShouldHaveZeroChipWaitingPeriod()
    {
        // Act
        var config = StateConfigurationProvider.GetConfiguration("CA");

        // Assert
        Assert.Equal(0, config.StateChipWaitingPeriod);
    }
}
