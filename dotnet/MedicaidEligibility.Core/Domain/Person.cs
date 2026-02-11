namespace MedicaidEligibility.Core.Domain;

/// <summary>
/// Represents a person/applicant in the Medicaid eligibility determination system.
/// </summary>
public class Person
{
    public int PersonId { get; set; }
    public int Age { get; set; }
    public string? Gender { get; set; }
    public bool IsPregnant { get; set; }
    public bool IsPostPartum { get; set; }
    public int? NumberOfExpectedChildren { get; set; }
    public bool IsStudent { get; set; }
    public bool IsMedicareEntitled { get; set; }
    public bool IsIncarcerated { get; set; }
    public string? CitizenshipStatus { get; set; }
    public string? ImmigrationStatus { get; set; }
    public bool IsFormerFosterCare { get; set; }
    public int? FosterCareAge { get; set; }
    public string? FosterCareState { get; set; }
    public bool HasMinimumEssentialCoverage { get; set; }
    public List<Relationship> Relationships { get; set; } = new();
    public Dictionary<string, object> Attributes { get; set; } = new();
}

/// <summary>
/// Represents an applicant with extended information for eligibility determination.
/// </summary>
public class Applicant : Person
{
    public decimal AnnualIncome { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string StateCode { get; set; } = string.Empty;
    public int ApplicationYear { get; set; }
    public bool PreviouslyDenied { get; set; }
    
    // Category indicators set during determination
    public string? AdultGroupCategoryIndicator { get; set; }
    public string? PregnancyCategoryIndicator { get; set; }
    public string? ParentCaretakerCategoryIndicator { get; set; }
    public string? ChildCategoryIndicator { get; set; }
    public string? OptionalTargetedLowIncomeChildIndicator { get; set; }
    public string? ChipTargetedLowIncomeChildIndicator { get; set; }
    
    // Income eligibility results
    public string? IncomeMedicaidEligibleIndicator { get; set; }
    public string? IncomeChipEligibleIndicator { get; set; }
    
    // Final determination results
    public string? MedicaidIndicator { get; set; }
    public string? ChipIndicator { get; set; }
    public string? AptcReferralIndicator { get; set; }
}

/// <summary>
/// Represents a relationship between two persons.
/// </summary>
public class Relationship
{
    public int RelatedPersonId { get; set; }
    public Person? RelatedPerson { get; set; }
    public RelationshipType Type { get; set; }
    public bool AttestPrimaryResponsibility { get; set; }
}

/// <summary>
/// Types of family relationships recognized by the system.
/// </summary>
public enum RelationshipType
{
    Self,
    Spouse,
    Parent,
    Stepparent,
    Child,
    Stepchild,
    Sibling,
    Grandparent,
    Grandchild,
    Aunt,
    Uncle,
    Nephew,
    Niece,
    Cousin,
    FosterParent,
    FosterChild,
    Other
}
