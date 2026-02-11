using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Income eligibility determination rule.
/// Migrated from app/models/magi/income.rb
/// 
/// Calculates income eligibility for both Medicaid and CHIP based on
/// the applicant's eligible categories and household income compared to FPL thresholds.
/// </summary>
public class IncomeRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var applicationYear = context.ApplicationYear;
        var calculatedIncome = context.GetValue<decimal>("Calculated Income");
        var applicantAge = context.GetValue<int>("Applicant Age");
        var household = context.GetValueOrDefault<MedicaidHousehold>("Medicaid Household");
        var householdSize = household?.HouseholdSize ?? 1;
        
        // Get FPL for current household
        var fpl = GetFplForHousehold(context.Config, applicationYear, householdSize);
        context.SetOutput("FPL", fpl);

        // Determine max eligible Medicaid category and threshold
        var (maxMedicaidCategory, maxMedicaidIncome) = GetMaxEligibleCategory(
            context, context.Config.MedicaidThresholds, fpl, householdSize, applicantAge, applicationYear);
        
        // Determine max eligible CHIP category and threshold  
        var (maxChipCategory, maxChipIncome) = GetMaxEligibleCategory(
            context, context.Config.ChipThresholds, fpl, householdSize, applicantAge, applicationYear);

        // Set category used and threshold outputs
        context.SetOutput("Category Used to Calculate Medicaid Income", maxMedicaidCategory);
        context.SetOutput("Category Used to Calculate CHIP Income", maxChipCategory);
        context.SetOutput("FPL * Percentage Medicaid", maxMedicaidIncome);
        context.SetOutput("FPL * Percentage CHIP", maxChipIncome);

        // Calculate income as percentage of FPL
        var incomeAsPercentFpl = fpl > 0 ? Math.Floor((calculatedIncome / fpl) * 100) : 0;
        context.SetOutput("Calculated Income as Percentage of FPL", incomeAsPercentFpl);

        // Determine Medicaid income eligibility
        DetermineMedicaidIncomeEligibility(context, maxMedicaidCategory, calculatedIncome, maxMedicaidIncome);
        
        // Determine CHIP income eligibility
        DetermineChipIncomeEligibility(context, maxChipCategory, calculatedIncome, maxChipIncome);
    }

    private decimal GetFplForHousehold(StateConfiguration config, int applicationYear, int householdSize)
    {
        var fplConfig = FplConfigurationProvider.GetFplConfiguration(config.StateCode, applicationYear);
        return fplConfig.GetFplForHouseholdSize(householdSize);
    }

    private (string category, decimal maxIncome) GetMaxEligibleCategory(
        RuleContext context,
        Dictionary<string, IncomeThreshold> thresholds,
        decimal fpl,
        int householdSize,
        int applicantAge,
        int applicationYear)
    {
        var eligibleCategories = new List<(string name, decimal threshold)>();

        foreach (var (categoryName, thresholdConfig) in thresholds)
        {
            // Check if applicant is eligible for this category
            var indicatorKey = GetCategoryIndicatorKey(categoryName);
            var indicator = context.Input.TryGetValue(indicatorKey, out var val) ? val?.ToString() : null;

            if (indicator == "Y")
            {
                try
                {
                    var thresholdAmount = IncomeThresholdCalculator.GetThreshold(
                        thresholdConfig, fpl, householdSize, applicantAge, applicationYear);
                    eligibleCategories.Add((categoryName, thresholdAmount));
                }
                catch
                {
                    // Skip categories that don't apply to this applicant's age, etc.
                }
            }
        }

        if (eligibleCategories.Count == 0)
        {
            return ("None", 0);
        }

        // Return the category with the highest threshold (most generous)
        var maxCategory = eligibleCategories.OrderByDescending(c => c.threshold).First();
        return (maxCategory.name, maxCategory.threshold);
    }

    private string GetCategoryIndicatorKey(string categoryName)
    {
        // Map category names to their indicator keys in the input
        return categoryName switch
        {
            "Adult Group Category" => "Applicant Adult Group Category Indicator",
            "Parent Caretaker Category" => "Applicant Parent Caretaker Category Indicator",
            "Pregnancy Category" => "Applicant Pregnancy Category Indicator",
            "Child Category" => "Applicant Child Category Indicator",
            "Optional Targeted Low Income Child" => "Applicant Optional Targeted Low Income Child Indicator",
            "CHIP Targeted Low Income Child" => "Applicant CHIP Targeted Low Income Child Indicator",
            _ => $"Applicant {categoryName} Indicator"
        };
    }

    private void DetermineMedicaidIncomeEligibility(
        RuleContext context, 
        string maxCategory, 
        decimal calculatedIncome, 
        decimal maxIncome)
    {
        if (maxCategory == "None")
        {
            context.SetOutput("Applicant Income Medicaid Eligible Indicator", "N");
            context.SetOutput("Income Medicaid Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income Medicaid Eligible Ineligibility Reason", IneligibilityReasons.NoEligibleCategory);
        }
        else if (calculatedIncome > maxIncome)
        {
            context.SetOutput("Applicant Income Medicaid Eligible Indicator", "N");
            context.SetOutput("Income Medicaid Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income Medicaid Eligible Ineligibility Reason", IneligibilityReasons.IncomeExceedsThreshold);
        }
        else
        {
            context.SetOutput("Applicant Income Medicaid Eligible Indicator", "Y");
            context.SetOutput("Income Medicaid Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income Medicaid Eligible Ineligibility Reason", IneligibilityReasons.Eligible);
        }
    }

    private void DetermineChipIncomeEligibility(
        RuleContext context, 
        string maxCategory, 
        decimal calculatedIncome, 
        decimal maxIncome)
    {
        if (maxCategory == "None")
        {
            context.SetOutput("Applicant Income CHIP Eligible Indicator", "N");
            context.SetOutput("Income CHIP Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income CHIP Eligible Ineligibility Reason", IneligibilityReasons.NoEligibleCategory);
        }
        else if (calculatedIncome > maxIncome)
        {
            context.SetOutput("Applicant Income CHIP Eligible Indicator", "N");
            context.SetOutput("Income CHIP Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income CHIP Eligible Ineligibility Reason", IneligibilityReasons.IncomeExceedsThreshold);
        }
        else
        {
            context.SetOutput("Applicant Income CHIP Eligible Indicator", "Y");
            context.SetOutput("Income CHIP Eligible Determination Date", context.CurrentDate);
            context.SetOutput("Income CHIP Eligible Ineligibility Reason", IneligibilityReasons.Eligible);
        }
    }
}
