namespace MedicaidEligibility.Core.Domain;

/// <summary>
/// Represents income eligibility threshold configuration for a category.
/// </summary>
public class IncomeThreshold
{
    /// <summary>
    /// Whether the threshold is expressed as a percentage of FPL ("Y") or fixed amount ("N").
    /// </summary>
    public string IsPercentage { get; set; } = "Y";
    
    /// <summary>
    /// Whether the threshold value is a monthly amount ("Y") or annual ("N").
    /// </summary>
    public string IsMonthly { get; set; } = "N";
    
    /// <summary>
    /// Method for determining threshold: "standard", "household_size", or "age".
    /// </summary>
    public string Method { get; set; } = "standard";
    
    /// <summary>
    /// Standard threshold value (when method is "standard").
    /// </summary>
    public int Threshold { get; set; }
    
    /// <summary>
    /// Whether the threshold varies by year.
    /// </summary>
    public string VariesYearly { get; set; } = "N";
    
    /// <summary>
    /// Whether the 5% income disregard is already included.
    /// </summary>
    public string IncludesDisregard { get; set; } = "N";
    
    /// <summary>
    /// Thresholds by household size (when method is "household_size").
    /// </summary>
    public List<decimal>? HouseholdSizeThresholds { get; set; }
    
    /// <summary>
    /// Additional amount per person beyond the household size array.
    /// </summary>
    public decimal AdditionalPerson { get; set; }
    
    /// <summary>
    /// Age-based thresholds (when method is "age").
    /// </summary>
    public List<AgeThreshold>? AgeThresholds { get; set; }
    
    /// <summary>
    /// Year-specific threshold configurations (when varies_yearly is "Y").
    /// </summary>
    public Dictionary<string, IncomeThreshold>? YearlyThresholds { get; set; }
}

/// <summary>
/// Represents an age-based threshold range.
/// </summary>
public class AgeThreshold
{
    public int Minimum { get; set; }
    public int Maximum { get; set; }
    public int Threshold { get; set; }
}

/// <summary>
/// Federal Poverty Level (FPL) configuration for a specific year.
/// </summary>
public class FplConfiguration
{
    /// <summary>
    /// Base FPL for household of 1.
    /// </summary>
    public int BaseFpl { get; set; }
    
    /// <summary>
    /// Amount to add per additional person.
    /// </summary>
    public int FplPerPerson { get; set; }
    
    /// <summary>
    /// Pre-calculated FPL values by household size (used for 2016 and similar years).
    /// </summary>
    public List<int>? FplByHouseholdSize { get; set; }
    
    /// <summary>
    /// Amount per extra person beyond the enumerated household sizes.
    /// </summary>
    public int FplPerExtraPerson { get; set; }
    
    /// <summary>
    /// Calculate FPL for a given household size.
    /// </summary>
    public decimal GetFplForHouseholdSize(int householdSize)
    {
        if (FplByHouseholdSize != null && FplByHouseholdSize.Count > 0)
        {
            // Use enumerated values when available (e.g., 2016 style)
            if (householdSize <= FplByHouseholdSize.Count)
            {
                return FplByHouseholdSize[householdSize - 1];
            }
            else
            {
                int extraPeople = householdSize - FplByHouseholdSize.Count;
                return FplByHouseholdSize[^1] + (extraPeople * FplPerExtraPerson);
            }
        }
        else
        {
            // Standard calculation
            return BaseFpl + ((householdSize - 1) * FplPerPerson);
        }
    }
}
