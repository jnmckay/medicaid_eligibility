using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Configuration;

/// <summary>
/// Configuration for a specific state's Medicaid/CHIP eligibility rules.
/// </summary>
public class StateConfiguration
{
    public string StateCode { get; set; } = string.Empty;
    
    // FPL Configuration by Year
    public Dictionary<string, FplConfiguration> Fpl { get; set; } = new();
    
    // Householding Options
    public string OptionHouseholdingMinorStudent { get; set; } = "Y";
    public string CountUnbornChildrenForHousehold { get; set; } = "02";
    public string OptionDenyResidencyToTemporaryResidentStudents { get; set; } = "N";
    public string OptionRequireWorkQuarters { get; set; } = "N";
    public string StateAppliesSevenYearLimit { get; set; } = "N";
    
    // CHIPRA 214 Options
    public string OptionChipra214ApplicableProgram { get; set; } = "01";
    public int OptionChipra214ChildAgeThreshold { get; set; } = 21;
    public string OptionChipra214AppliesTo { get; set; } = "01";
    public string OptionChipra214ChipAppliesTo { get; set; } = "01";
    
    // Parent Caretaker Options
    public string DeprivationRequirementRetained { get; set; } = "N";
    public string OptionCaretakerRelativeRelationship { get; set; } = "00";
    public string OptionDependentStudent { get; set; } = "N";
    public int StateUnemployedStandard { get; set; } = 100;
    
    // Adult Group Options
    public string OptionAdultGroup { get; set; } = "Y";
    public string OptionYoungAdults { get; set; } = "Y";
    public int YoungAdultAgeThreshold { get; set; } = 21;
    public int FosterCareAgeThreshold { get; set; } = 18;
    public string InStateFosterCareRequired { get; set; } = "N";
    
    // Refugee Options
    public string StateOffersRefugeeMedicalAssistance { get; set; } = "Y";
    public string RefugeeMedicalAssistanceIncomeRequirement { get; set; } = "Y";
    public IncomeThreshold? RefugeeMedicalAssistanceThreshold { get; set; }
    
    // CHIP Options
    public string ChipForPregnantWomen { get; set; } = "Y";
    public string OptionCoverUnbornChild { get; set; } = "Y";
    public int PercentFplUnbornChild { get; set; } = 100;
    public string ChipForStateHealthBenefits { get; set; } = "01";
    public int StateHealthBenefitsFplStandard { get; set; } = 100;
    public int StateChipWaitingPeriod { get; set; } = 0;
    
    // Optional Targeted Low Income Child Options
    public string OptionalTargetedLowIncomeChildGroup { get; set; } = "Y";
    public int OptionalTargetedLowIncomeChildAgeHighThreshold { get; set; } = 19;
    public int OptionalTargetedLowIncomeChildAgeLowThreshold { get; set; } = 0;
    public string ChipTargetedLowIncomeChildGroup { get; set; } = "Y";
    public int ChipTargetedLowIncomeChildAgeHighThreshold { get; set; } = 19;
    public int ChipTargetedLowIncomeChildAgeLowThreshold { get; set; } = 0;
    
    // Medicaid Thresholds
    public Dictionary<string, IncomeThreshold> MedicaidThresholds { get; set; } = new();
    
    // CHIP Thresholds
    public Dictionary<string, IncomeThreshold> ChipThresholds { get; set; } = new();
}

/// <summary>
/// System-wide configuration constants.
/// </summary>
public class SystemConfiguration
{
    public int ChildAgeThreshold { get; set; } = 19;
    public int DependentAgeThreshold { get; set; } = 18;
    public int AdultMinAge { get; set; } = 19;
    public int AdultMaxAge { get; set; } = 64;
}
