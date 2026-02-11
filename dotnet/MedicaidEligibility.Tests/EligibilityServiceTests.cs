using Xunit;
using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;
using MedicaidEligibility.Core.Services;

namespace MedicaidEligibility.Tests;

/// <summary>
/// Tests for the eligibility determination service.
/// </summary>
public class EligibilityServiceTests
{
    private readonly EligibilityService _service;

    public EligibilityServiceTests()
    {
        _service = new EligibilityService();
    }

    [Fact]
    public void DetermineEligibility_AdultUnder138Fpl_ShouldBeEligibleForMedicaid()
    {
        // Arrange - Adult (age 35) in California with income at 100% FPL
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 35,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsPostPartum = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false,
                PreviouslyDenied = false
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 15000, // Below 138% FPL for adult
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 15000 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ApplicantId);
        Assert.NotNull(result.Medicaid);
        Assert.Equal("Y", result.Medicaid.Indicator);
        Assert.NotNull(result.AdultGroupCategory);
        Assert.Equal("Y", result.AdultGroupCategory.Indicator);
    }

    [Fact]
    public void DetermineEligibility_PregnantWoman_ShouldBeEligibleUnderPregnancyCategory()
    {
        // Arrange - Pregnant woman in California
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 28,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = true,
                IsPostPartum = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 25000, // Below 213% FPL for pregnancy in CA
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 25000 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.PregnancyCategory);
        Assert.Equal("Y", result.PregnancyCategory.Indicator);
        Assert.NotNull(result.Medicaid);
        Assert.Equal("Y", result.Medicaid.Indicator);
    }

    [Fact]
    public void DetermineEligibility_Child_ShouldBeEligibleUnderChildCategory()
    {
        // Arrange - Child (age 10) in California
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 10,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 35000, // Below 266% FPL for children in CA
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 35000 },
                    new HouseholdMember { PersonId = 2, IsApplicant = false, Income = 0 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.ChildCategory);
        Assert.Equal("Y", result.ChildCategory.Indicator);
        Assert.NotNull(result.Medicaid);
        Assert.Equal("Y", result.Medicaid.Indicator);
    }

    [Fact]
    public void DetermineEligibility_HighIncome_ShouldNotBeEligible()
    {
        // Arrange - Adult with income above all thresholds
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 40,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 100000, // Well above thresholds
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 100000 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Medicaid);
        Assert.Equal("N", result.Medicaid.Indicator);
        Assert.Equal("Y", result.AptcReferralIndicator); // Should be referred to marketplace
    }

    [Fact]
    public void DetermineEligibility_Incarcerated_ShouldNotBeEligibleForChip()
    {
        // Arrange - Incarcerated child
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 16,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsMedicareEntitled = false,
                IsIncarcerated = true
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 20000,
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 20000 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Chip);
        Assert.Equal("N", result.Chip.Indicator);
        Assert.Equal(405, result.Chip.IneligibilityReason); // Incarcerated
    }

    [Fact]
    public void DetermineEligibility_ParentWithQualifiedChildren_ShouldBeEligibleUnderParentCategory()
    {
        // Arrange - Parent with qualified child
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 32,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 18000,
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 18000 },
                    new HouseholdMember { PersonId = 2, IsApplicant = false, Income = 0 }
                }
            },
            QualifiedChildren = new List<QualifiedChildInfo>
            {
                new QualifiedChildInfo
                {
                    PersonId = 2,
                    DependentAgeIndicator = "Y",
                    RelationshipIndicator = "Y",
                    DeprivedChildIndicator = "X"
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.ParentCaretakerCategory);
        Assert.Equal("Y", result.ParentCaretakerCategory.Indicator);
    }

    [Fact]
    public void DetermineEligibility_PreviouslyDenied_ShouldNotBeEligible()
    {
        // Arrange - Previously denied applicant
        var request = new EligibilityRequest
        {
            Applicant = new Applicant
            {
                PersonId = 1,
                Age = 35,
                StateCode = "CA",
                ApplicationYear = 2024,
                IsPregnant = false,
                IsMedicareEntitled = false,
                IsIncarcerated = false,
                PreviouslyDenied = true
            },
            Household = new MedicaidHousehold
            {
                HouseholdId = 1,
                PrimaryApplicantId = 1,
                StateCode = "CA",
                ApplicationYear = 2024,
                CalculatedIncome = 15000,
                Members = new List<HouseholdMember>
                {
                    new HouseholdMember { PersonId = 1, IsApplicant = true, Income = 15000 }
                }
            },
            StateCode = "CA",
            ApplicationYear = 2024
        };

        // Act
        var result = _service.DetermineEligibility(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Medicaid);
        Assert.Equal("N", result.Medicaid.Indicator);
        Assert.Equal(123, result.Medicaid.IneligibilityReason); // Previously denied
    }
}
