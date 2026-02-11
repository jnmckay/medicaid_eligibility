using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Configuration;

/// <summary>
/// Provides state-specific configurations for Medicaid/CHIP eligibility.
/// </summary>
public static class StateConfigurationProvider
{
    /// <summary>
    /// Get the default configuration (used as base for all states).
    /// </summary>
    public static StateConfiguration GetDefaultConfiguration()
    {
        return new StateConfiguration
        {
            StateCode = "default",
            Fpl = FplConfigurationProvider.GetDefaultFplConfigurations(),
            OptionHouseholdingMinorStudent = "Y",
            CountUnbornChildrenForHousehold = "02",
            OptionDenyResidencyToTemporaryResidentStudents = "N",
            OptionRequireWorkQuarters = "N",
            StateAppliesSevenYearLimit = "N",
            OptionChipra214ApplicableProgram = "01",
            OptionChipra214ChildAgeThreshold = 21,
            OptionChipra214AppliesTo = "01",
            OptionChipra214ChipAppliesTo = "01",
            DeprivationRequirementRetained = "N",
            OptionCaretakerRelativeRelationship = "00",
            OptionDependentStudent = "N",
            StateUnemployedStandard = 100,
            OptionAdultGroup = "Y",
            OptionYoungAdults = "Y",
            YoungAdultAgeThreshold = 21,
            FosterCareAgeThreshold = 18,
            InStateFosterCareRequired = "N",
            StateOffersRefugeeMedicalAssistance = "Y",
            RefugeeMedicalAssistanceIncomeRequirement = "Y",
            RefugeeMedicalAssistanceThreshold = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 100
            },
            ChipForPregnantWomen = "Y",
            OptionCoverUnbornChild = "Y",
            PercentFplUnbornChild = 100,
            ChipForStateHealthBenefits = "01",
            StateHealthBenefitsFplStandard = 100,
            StateChipWaitingPeriod = 0,
            OptionalTargetedLowIncomeChildGroup = "Y",
            OptionalTargetedLowIncomeChildAgeHighThreshold = 19,
            OptionalTargetedLowIncomeChildAgeLowThreshold = 0,
            ChipTargetedLowIncomeChildGroup = "Y",
            ChipTargetedLowIncomeChildAgeHighThreshold = 19,
            ChipTargetedLowIncomeChildAgeLowThreshold = 0,
            MedicaidThresholds = new Dictionary<string, IncomeThreshold>
            {
                ["Adult Group Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 },
                ["Parent Caretaker Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 },
                ["Pregnancy Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 },
                ["Child Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 },
                ["Optional Targeted Low Income Child"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 }
            },
            ChipThresholds = new Dictionary<string, IncomeThreshold>
            {
                ["Pregnancy Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 133 },
                ["Child Category"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 },
                ["CHIP Targeted Low Income Child"] = new IncomeThreshold { IsPercentage = "Y", Method = "standard", Threshold = 100 }
            }
        };
    }

    /// <summary>
    /// Get California (Medi-Cal) specific configuration.
    /// Medi-Cal is California's Medicaid program with generous income thresholds.
    /// </summary>
    public static StateConfiguration GetCaliforniaConfiguration()
    {
        var config = GetDefaultConfiguration();
        config.StateCode = "CA";
        
        // California specific options
        config.OptionAdultGroup = "Y";
        config.OptionYoungAdults = "Y";
        config.YoungAdultAgeThreshold = 26;
        config.FosterCareAgeThreshold = 26;
        config.InStateFosterCareRequired = "N";
        config.StateOffersRefugeeMedicalAssistance = "Y";
        config.ChipForPregnantWomen = "N"; // CA covers pregnant women under Medi-Cal
        config.OptionCoverUnbornChild = "Y";
        config.PercentFplUnbornChild = 213;
        config.StateChipWaitingPeriod = 0;
        config.OptionalTargetedLowIncomeChildGroup = "Y";
        config.OptionalTargetedLowIncomeChildAgeHighThreshold = 19;
        config.ChipTargetedLowIncomeChildGroup = "Y";
        config.ChipTargetedLowIncomeChildAgeHighThreshold = 19;
        
        // Medi-Cal Income Thresholds
        // Children (0-19): 266% FPL
        // Pregnant Women: 213% FPL  
        // Adults (19-64): 138% FPL (ACA expansion)
        config.MedicaidThresholds = new Dictionary<string, IncomeThreshold>
        {
            ["Adult Group Category"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 138  // 138% FPL for adults
            },
            ["Parent Caretaker Category"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 138  // 138% FPL for parent caretakers
            },
            ["Pregnancy Category"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 213  // 213% FPL for pregnant women
            },
            ["Child Category"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "age",
                AgeThresholds = new List<AgeThreshold>
                {
                    new AgeThreshold { Minimum = 0, Maximum = 19, Threshold = 266 }  // 266% FPL for children
                }
            },
            ["Optional Targeted Low Income Child"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 266  // 266% FPL
            }
        };

        // CHIP Thresholds (for children above Medi-Cal limits)
        config.ChipThresholds = new Dictionary<string, IncomeThreshold>
        {
            ["Child Category"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "standard",
                Threshold = 322  // Higher threshold for CHIP
            },
            ["CHIP Targeted Low Income Child"] = new IncomeThreshold
            {
                IsPercentage = "Y",
                Method = "age",
                AgeThresholds = new List<AgeThreshold>
                {
                    new AgeThreshold { Minimum = 0, Maximum = 19, Threshold = 322 }
                }
            }
        };

        return config;
    }

    /// <summary>
    /// Get configuration for a specific state.
    /// </summary>
    public static StateConfiguration GetConfiguration(string stateCode)
    {
        return stateCode.ToUpperInvariant() switch
        {
            "CA" => GetCaliforniaConfiguration(),
            _ => GetDefaultConfiguration()
        };
    }
}
