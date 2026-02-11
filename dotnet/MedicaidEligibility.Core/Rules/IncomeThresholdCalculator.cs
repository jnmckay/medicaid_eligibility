using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Helper methods for calculating income thresholds.
/// Migrated from app/models/income_threshold.rb
/// </summary>
public static class IncomeThresholdCalculator
{
    /// <summary>
    /// Calculate the actual income threshold amount based on configuration.
    /// </summary>
    /// <param name="threshold">The threshold value (percentage or fixed amount)</param>
    /// <param name="isPercentage">Whether threshold is percentage ("Y") or fixed ("N")</param>
    /// <param name="isMonthly">Whether threshold is monthly ("Y") or annual ("N")</param>
    /// <param name="fpl">The Federal Poverty Level amount</param>
    /// <param name="addDisregard">Whether to add the 5% income disregard</param>
    public static decimal GetIncomeAmount(
        int threshold, 
        string isPercentage, 
        string isMonthly, 
        decimal fpl, 
        bool addDisregard = true)
    {
        if (isPercentage == "Y")
        {
            // Percentage of FPL (with optional 5% disregard)
            var effectiveThreshold = addDisregard ? threshold + 5 : threshold;
            return effectiveThreshold * 0.01m * fpl;
        }
        else
        {
            // Fixed amount
            var disregard = addDisregard ? 0.05m * fpl : 0;
            
            if (isMonthly == "Y")
            {
                return (threshold * 12) + disregard;
            }
            else
            {
                return threshold + disregard;
            }
        }
    }

    /// <summary>
    /// Get the income threshold for a specific category based on configuration.
    /// Handles different threshold methods: standard, household_size, and age.
    /// </summary>
    public static decimal GetThreshold(
        IncomeThreshold category, 
        decimal fpl, 
        int householdSize, 
        int applicantAge, 
        int applicationYear)
    {
        // Handle yearly variations
        if (category.VariesYearly == "Y" && category.YearlyThresholds != null)
        {
            var yearKey = applicationYear.ToString();
            if (category.YearlyThresholds.TryGetValue(yearKey, out var yearlyThreshold))
            {
                return GetThreshold(yearlyThreshold, fpl, householdSize, applicantAge, applicationYear);
            }
        }

        int threshold;

        switch (category.Method.ToLowerInvariant())
        {
            case "standard":
                threshold = category.Threshold;
                break;

            case "household_size":
                if (category.HouseholdSizeThresholds != null && category.HouseholdSizeThresholds.Count > 0)
                {
                    if (householdSize < category.HouseholdSizeThresholds.Count)
                    {
                        threshold = (int)category.HouseholdSizeThresholds[householdSize];
                    }
                    else
                    {
                        var lastThreshold = category.HouseholdSizeThresholds[^1];
                        var extraPeople = householdSize - category.HouseholdSizeThresholds.Count + 1;
                        threshold = (int)(lastThreshold + (extraPeople * category.AdditionalPerson));
                    }
                }
                else
                {
                    threshold = category.Threshold;
                }
                break;

            case "age":
                if (category.AgeThresholds != null)
                {
                    var ageGroup = category.AgeThresholds.FirstOrDefault(
                        g => applicantAge >= g.Minimum && applicantAge <= g.Maximum);
                    
                    if (ageGroup != null)
                    {
                        threshold = ageGroup.Threshold;
                    }
                    else
                    {
                        throw new InvalidOperationException(
                            $"No threshold defined for applicant age {applicantAge}");
                    }
                }
                else
                {
                    threshold = category.Threshold;
                }
                break;

            default:
                throw new InvalidOperationException($"Undefined threshold method: {category.Method}");
        }

        // Apply disregard handling
        var includesDisregard = category.IncludesDisregard == "Y";
        return GetIncomeAmount(
            threshold, 
            category.IsPercentage, 
            category.IsMonthly, 
            fpl, 
            addDisregard: !includesDisregard);
    }
}
