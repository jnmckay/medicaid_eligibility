namespace MedicaidEligibility.Core.Domain;

/// <summary>
/// Represents the result of an eligibility determination.
/// </summary>
public class EligibilityResult
{
    public int ApplicantId { get; set; }
    public DateTime DeterminationDate { get; set; }
    
    // Category Eligibility Results
    public CategoryDetermination? AdultGroupCategory { get; set; }
    public CategoryDetermination? PregnancyCategory { get; set; }
    public CategoryDetermination? ParentCaretakerCategory { get; set; }
    public CategoryDetermination? ChildCategory { get; set; }
    public CategoryDetermination? OptionalTargetedLowIncomeChild { get; set; }
    public CategoryDetermination? ChipTargetedLowIncomeChild { get; set; }
    
    // Income Eligibility Results
    public IncomeDetermination? MedicaidIncome { get; set; }
    public IncomeDetermination? ChipIncome { get; set; }
    
    // Final Determination
    public FinalDetermination? Medicaid { get; set; }
    public FinalDetermination? Chip { get; set; }
    
    // Referral
    public string? AptcReferralIndicator { get; set; }
    public int? AptcReferralIneligibilityReason { get; set; }
    
    // Additional Information
    public decimal? CalculatedIncomeAsPercentOfFpl { get; set; }
    public decimal? Fpl { get; set; }
    public string? CategoryUsedForMedicaid { get; set; }
    public string? CategoryUsedForChip { get; set; }
}

/// <summary>
/// Represents a category determination result.
/// </summary>
public class CategoryDetermination
{
    public string Indicator { get; set; } = "N";
    public DateTime DeterminationDate { get; set; }
    public int IneligibilityReason { get; set; }
}

/// <summary>
/// Represents an income-based eligibility determination.
/// </summary>
public class IncomeDetermination
{
    public string EligibleIndicator { get; set; } = "N";
    public DateTime DeterminationDate { get; set; }
    public int IneligibilityReason { get; set; }
    public string? CategoryUsed { get; set; }
    public decimal? ThresholdAmount { get; set; }
}

/// <summary>
/// Represents a final eligibility determination.
/// </summary>
public class FinalDetermination
{
    public string Indicator { get; set; } = "N";
    public DateTime DeterminationDate { get; set; }
    public int IneligibilityReason { get; set; }
}

/// <summary>
/// Common ineligibility reason codes used in the system.
/// </summary>
public static class IneligibilityReasons
{
    // Success/Eligible
    public const int Eligible = 999;
    
    // Medicaid/CHIP General
    public const int NotEligible = 106;
    public const int ChipNotEligible = 107;
    public const int PreviouslyDenied = 123;
    public const int Incarcerated = 405;
    public const int AptcReferralNotNeeded = 406;
    
    // Category Specific
    public const int ChildAgeExceeded = 115;
    public const int MedicareEntitled = 117;
    public const int PregnancyIneligible = 122;
    public const int AgeRequirementNotMet = 123;
    public const int NotPregnant = 124;
    public const int NoQualifiedChildren = 146;
    public const int YoungAdultAgeExceeded = 394;
    public const int NoEligibleCategory = 401;
    public const int IncomeExceedsThreshold = 402;
    public const int DependentChildNotCovered = 411;
    public const int StateDoesNotOfferCategory = 555;
}
