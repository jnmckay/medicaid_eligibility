namespace MedicaidEligibility.Api.Models;

/// <summary>
/// API request model for eligibility determination.
/// </summary>
public class EligibilityRequestDto
{
    /// <summary>
    /// Applicant information.
    /// </summary>
    public required ApplicantDto Applicant { get; set; }
    
    /// <summary>
    /// Household information for income calculation.
    /// </summary>
    public required HouseholdDto Household { get; set; }
    
    /// <summary>
    /// Optional list of qualified children for parent/caretaker determination.
    /// </summary>
    public List<QualifiedChildDto>? QualifiedChildren { get; set; }
    
    /// <summary>
    /// State code for state-specific rules (default: uses applicant's state).
    /// </summary>
    public string? StateCode { get; set; }
    
    /// <summary>
    /// Application year for FPL lookup (default: current year).
    /// </summary>
    public int? ApplicationYear { get; set; }
}

/// <summary>
/// Applicant information for eligibility determination.
/// </summary>
public class ApplicantDto
{
    /// <summary>
    /// Unique identifier for the applicant.
    /// </summary>
    public int PersonId { get; set; }
    
    /// <summary>
    /// Applicant's age in years.
    /// </summary>
    public int Age { get; set; }
    
    /// <summary>
    /// State of residence (2-letter code).
    /// </summary>
    public string StateCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the applicant is pregnant.
    /// </summary>
    public bool IsPregnant { get; set; }
    
    /// <summary>
    /// Whether the applicant is within the postpartum period.
    /// </summary>
    public bool IsPostPartum { get; set; }
    
    /// <summary>
    /// Whether the applicant is entitled to Medicare.
    /// </summary>
    public bool IsMedicareEntitled { get; set; }
    
    /// <summary>
    /// Whether the applicant is currently incarcerated.
    /// </summary>
    public bool IsIncarcerated { get; set; }
    
    /// <summary>
    /// Whether the applicant was previously denied.
    /// </summary>
    public bool PreviouslyDenied { get; set; }
}

/// <summary>
/// Household information for income calculation.
/// </summary>
public class HouseholdDto
{
    /// <summary>
    /// Number of people in the household.
    /// </summary>
    public int HouseholdSize { get; set; }
    
    /// <summary>
    /// Calculated annual household income (MAGI).
    /// </summary>
    public decimal CalculatedIncome { get; set; }
}

/// <summary>
/// Qualified child information for parent/caretaker determination.
/// </summary>
public class QualifiedChildDto
{
    public int PersonId { get; set; }
    public string DependentAgeIndicator { get; set; } = "Y";
    public string RelationshipIndicator { get; set; } = "Y";
    public string DeprivedChildIndicator { get; set; } = "X";
}

/// <summary>
/// API response model for eligibility determination.
/// </summary>
public class EligibilityResponseDto
{
    public int ApplicantId { get; set; }
    public DateTime DeterminationDate { get; set; }
    
    /// <summary>
    /// Final Medicaid eligibility determination.
    /// </summary>
    public DeterminationResultDto? Medicaid { get; set; }
    
    /// <summary>
    /// Final CHIP eligibility determination.
    /// </summary>
    public DeterminationResultDto? Chip { get; set; }
    
    /// <summary>
    /// Category eligibility details.
    /// </summary>
    public CategoryEligibilityDto? Categories { get; set; }
    
    /// <summary>
    /// Income eligibility details.
    /// </summary>
    public IncomeEligibilityDto? Income { get; set; }
    
    /// <summary>
    /// Whether referral to APTC/marketplace is recommended.
    /// </summary>
    public bool AptcReferral { get; set; }
}

public class DeterminationResultDto
{
    public bool IsEligible { get; set; }
    public DateTime DeterminationDate { get; set; }
    public int? IneligibilityReasonCode { get; set; }
    public string? IneligibilityReasonDescription { get; set; }
}

public class CategoryEligibilityDto
{
    public CategoryDetailDto? AdultGroup { get; set; }
    public CategoryDetailDto? Pregnancy { get; set; }
    public CategoryDetailDto? ParentCaretaker { get; set; }
    public CategoryDetailDto? Child { get; set; }
}

public class CategoryDetailDto
{
    public bool IsEligible { get; set; }
    public int? ReasonCode { get; set; }
}

public class IncomeEligibilityDto
{
    public decimal? FederalPovertyLevel { get; set; }
    public decimal? IncomeAsPercentOfFpl { get; set; }
    public string? CategoryUsedForMedicaid { get; set; }
    public string? CategoryUsedForChip { get; set; }
    public decimal? MedicaidThreshold { get; set; }
    public decimal? ChipThreshold { get; set; }
    public bool MedicaidIncomeEligible { get; set; }
    public bool ChipIncomeEligible { get; set; }
}
