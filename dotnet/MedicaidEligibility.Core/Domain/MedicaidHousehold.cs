namespace MedicaidEligibility.Core.Domain;

/// <summary>
/// Represents a Medicaid household used for income calculation and eligibility determination.
/// Based on MAGI (Modified Adjusted Gross Income) household rules.
/// </summary>
public class MedicaidHousehold
{
    public int HouseholdId { get; set; }
    public int PrimaryApplicantId { get; set; }
    public Applicant? PrimaryApplicant { get; set; }
    public List<HouseholdMember> Members { get; set; } = new();
    public int HouseholdSize => Members.Count;
    public decimal TotalHouseholdIncome => Members.Sum(m => m.Income);
    
    /// <summary>
    /// Calculated income for the household (MAGI-based).
    /// </summary>
    public decimal CalculatedIncome { get; set; }
    
    /// <summary>
    /// State code for which this household is being evaluated.
    /// </summary>
    public string StateCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Application year for FPL lookup.
    /// </summary>
    public int ApplicationYear { get; set; }
}

/// <summary>
/// Represents a member of a Medicaid household.
/// </summary>
public class HouseholdMember
{
    public int PersonId { get; set; }
    public Person? Person { get; set; }
    public decimal Income { get; set; }
    public HouseholdMemberRole Role { get; set; }
    public bool IsApplicant { get; set; }
    public bool IsTaxFiler { get; set; }
    public bool IsTaxDependent { get; set; }
}

/// <summary>
/// Role of a household member.
/// </summary>
public enum HouseholdMemberRole
{
    Applicant,
    Spouse,
    Parent,
    Child,
    Dependent,
    Other
}

/// <summary>
/// Represents the physical household (people living together).
/// </summary>
public class PhysicalHousehold
{
    public List<Person> People { get; set; } = new();
    
    public bool ContainsPerson(int personId)
    {
        return People.Any(p => p.PersonId == personId);
    }
}

/// <summary>
/// Represents a tax return for household determination.
/// </summary>
public class TaxReturn
{
    public List<Person> Filers { get; set; } = new();
    public List<Person> Dependents { get; set; } = new();
    public decimal TotalIncome { get; set; }
}
