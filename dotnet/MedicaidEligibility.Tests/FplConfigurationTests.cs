using Xunit;
using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Tests;

/// <summary>
/// Tests for FPL configuration and calculations.
/// </summary>
public class FplConfigurationTests
{
    [Fact]
    public void GetFplConfiguration_Default2024_ShouldReturnCorrectValues()
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("default", 2024);

        // Assert
        Assert.Equal(15060, config.BaseFpl);
        Assert.Equal(5380, config.FplPerPerson);
    }

    [Fact]
    public void GetFplConfiguration_Alaska2024_ShouldReturnHigherValues()
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("AK", 2024);

        // Assert
        Assert.Equal(18810, config.BaseFpl);
        Assert.True(config.BaseFpl > 15060); // Higher than default
    }

    [Fact]
    public void GetFplConfiguration_Hawaii2024_ShouldReturnHigherValues()
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("HI", 2024);

        // Assert
        Assert.Equal(17320, config.BaseFpl);
        Assert.True(config.BaseFpl > 15060); // Higher than default
    }

    [Theory]
    [InlineData(1, 15060)]
    [InlineData(2, 20440)]
    [InlineData(3, 25820)]
    [InlineData(4, 31200)]
    public void GetFplForHouseholdSize_2024_ShouldCalculateCorrectly(int householdSize, decimal expectedFpl)
    {
        // Arrange
        var config = FplConfigurationProvider.GetFplConfiguration("default", 2024);

        // Act
        var fpl = config.GetFplForHouseholdSize(householdSize);

        // Assert
        Assert.Equal(expectedFpl, fpl);
    }

    [Fact]
    public void GetFplConfiguration_2016_ShouldUseEnumeratedValues()
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("default", 2016);

        // Assert
        Assert.NotNull(config.FplByHouseholdSize);
        Assert.Equal(11880, config.GetFplForHouseholdSize(1));
        Assert.Equal(16020, config.GetFplForHouseholdSize(2));
    }

    [Fact]
    public void GetFplConfiguration_FutureYear_ShouldUseLatestAvailable()
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("default", 2030);

        // Assert - Should get 2026 values (latest available)
        Assert.Equal(16240, config.BaseFpl);
    }

    [Theory]
    [InlineData(2022, 13590)]
    [InlineData(2023, 14580)]
    [InlineData(2024, 15060)]
    [InlineData(2025, 15650)]
    [InlineData(2026, 16240)]
    public void GetFplConfiguration_CurrentYears_ShouldHaveUpdatedValues(int year, int expectedBaseFpl)
    {
        // Act
        var config = FplConfigurationProvider.GetFplConfiguration("default", year);

        // Assert
        Assert.Equal(expectedBaseFpl, config.BaseFpl);
    }
}
