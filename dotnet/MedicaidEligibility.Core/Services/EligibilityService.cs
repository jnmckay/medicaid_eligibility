using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;
using MedicaidEligibility.Core.Rules;

namespace MedicaidEligibility.Core.Services;

/// <summary>
/// Request for eligibility determination.
/// </summary>
public class EligibilityRequest
{
    public required Applicant Applicant { get; set; }
    public required MedicaidHousehold Household { get; set; }
    public List<QualifiedChildInfo>? QualifiedChildren { get; set; }
    public string? StateCode { get; set; }
    public int? ApplicationYear { get; set; }
}

/// <summary>
/// Information about a qualified child for parent/caretaker determination.
/// </summary>
public class QualifiedChildInfo
{
    public int PersonId { get; set; }
    public string DependentAgeIndicator { get; set; } = "N";
    public string RelationshipIndicator { get; set; } = "N";
    public string DeprivedChildIndicator { get; set; } = "X";
}

/// <summary>
/// Main service for determining Medicaid/CHIP eligibility.
/// Orchestrates the MAGI rules engine migrated from Ruby.
/// </summary>
public class EligibilityService
{
    private readonly SystemConfiguration _systemConfig;

    public EligibilityService(SystemConfiguration? systemConfig = null)
    {
        _systemConfig = systemConfig ?? new SystemConfiguration();
    }

    /// <summary>
    /// Determine eligibility for an applicant.
    /// </summary>
    public EligibilityResult DetermineEligibility(EligibilityRequest request)
    {
        var applicant = request.Applicant;
        var household = request.Household;
        var stateCode = request.StateCode ?? applicant.StateCode ?? "default";
        var applicationYear = request.ApplicationYear ?? applicant.ApplicationYear;

        // Get state configuration
        var stateConfig = StateConfigurationProvider.GetConfiguration(stateCode);
        
        // Build initial input dictionary
        var input = BuildInitialInput(applicant, household, request.QualifiedChildren, applicationYear);

        // Create rule context
        var context = new RuleContext(stateConfig, _systemConfig, input);

        // Run category determination rules
        RunCategoryRules(context);

        // Copy category indicators back to input for income rule
        CopyCategoryIndicatorsToInput(context);

        // Run income rule
        var incomeRule = new IncomeRule();
        incomeRule.Run(context);

        // Copy income eligibility to input for final determination
        CopyIncomeEligibilityToInput(context);

        // Run preliminary determination
        RunPreliminaryDetermination(context);

        // Run final eligibility rules
        var medicaidRule = new MedicaidEligibilityRule();
        medicaidRule.Run(context);

        var chipRule = new ChipEligibilityRule();
        chipRule.Run(context);

        // Build and return result
        return BuildResult(applicant.PersonId, context);
    }

    private Dictionary<string, object> BuildInitialInput(
        Applicant applicant,
        MedicaidHousehold household,
        List<QualifiedChildInfo>? qualifiedChildren,
        int applicationYear)
    {
        var input = new Dictionary<string, object>
        {
            ["Application Year"] = applicationYear,
            ["Applicant Age"] = applicant.Age,
            ["Calculated Income"] = household.CalculatedIncome,
            ["Medicaid Household"] = household,
            
            // Pregnancy indicators
            ["Applicant Pregnant Indicator"] = applicant.IsPregnant ? "Y" : "N",
            ["Applicant Post Partum Period Indicator"] = applicant.IsPostPartum ? "Y" : "N",
            
            // Medicare and incarceration
            ["Medicare Entitlement Indicator"] = applicant.IsMedicareEntitled ? "Y" : "N",
            ["Incarceration Status"] = applicant.IsIncarcerated ? "Y" : "N",
            
            // Dependent child covered (default to Y if not specified)
            ["Applicant Dependent Child Covered Indicator"] = "Y",
            
            // Previous denial
            ["Previously Denied"] = applicant.PreviouslyDenied ? "Y" : "N",
            
            // CHIP-specific indicators (default to X meaning not applicable unless set)
            ["Applicant Unborn Child Indicator"] = "X",
            ["Applicant State Health Benefits CHIP Indicator"] = "X",
            ["Applicant CHIP Waiting Period Satisfied Indicator"] = "X",
        };

        // Add qualified children for parent/caretaker determination
        if (qualifiedChildren != null && qualifiedChildren.Count > 0)
        {
            var childList = qualifiedChildren.Select(c => new Dictionary<string, object>
            {
                ["Person ID"] = c.PersonId,
                ["Child of Caretaker Dependent Age Indicator"] = c.DependentAgeIndicator,
                ["Child of Caretaker Relationship Indicator"] = c.RelationshipIndicator,
                ["Child of Caretaker Deprived Child Indicator"] = c.DeprivedChildIndicator
            }).ToList();
            
            input["Qualified Children List"] = childList;
        }
        else
        {
            input["Qualified Children List"] = new List<Dictionary<string, object>>();
        }

        return input;
    }

    private void RunCategoryRules(RuleContext context)
    {
        // Pregnancy Category
        var pregnancyRule = new PregnancyRule();
        pregnancyRule.Run(context);

        // Child Category
        var childRule = new ChildRule();
        childRule.Run(context);

        // Parent Caretaker Category
        var parentCaretakerRule = new ParentCaretakerRule();
        parentCaretakerRule.Run(context);

        // Adult Group Category (needs pregnancy indicator from pregnancy rule)
        context.Input["Applicant Pregnancy Category Indicator"] = 
            context.Output.TryGetValue("Applicant Pregnancy Category Indicator", out var pi) ? pi : "N";
        
        var adultGroupRule = new AdultGroupRule();
        adultGroupRule.Run(context);
    }

    private void CopyCategoryIndicatorsToInput(RuleContext context)
    {
        var categoryKeys = new[]
        {
            "Applicant Adult Group Category Indicator",
            "Applicant Pregnancy Category Indicator",
            "Applicant Parent Caretaker Category Indicator",
            "Applicant Child Category Indicator"
        };

        foreach (var key in categoryKeys)
        {
            if (context.Output.TryGetValue(key, out var value))
            {
                context.Input[key] = value;
            }
        }

        // Set default values for optional/CHIP indicators if not already set
        if (!context.Input.ContainsKey("Applicant Optional Targeted Low Income Child Indicator"))
        {
            // Use Child Category indicator as basis for optional targeted low income
            var childIndicator = context.Output.TryGetValue("Applicant Child Category Indicator", out var ci) 
                ? ci?.ToString() : "N";
            context.Input["Applicant Optional Targeted Low Income Child Indicator"] = childIndicator;
        }

        if (!context.Input.ContainsKey("Applicant CHIP Targeted Low Income Child Indicator"))
        {
            var childIndicator = context.Output.TryGetValue("Applicant Child Category Indicator", out var ci)
                ? ci?.ToString() : "N";
            context.Input["Applicant CHIP Targeted Low Income Child Indicator"] = childIndicator;
        }
    }

    private void CopyIncomeEligibilityToInput(RuleContext context)
    {
        var incomeKeys = new[]
        {
            "Applicant Income Medicaid Eligible Indicator",
            "Applicant Income CHIP Eligible Indicator"
        };

        foreach (var key in incomeKeys)
        {
            if (context.Output.TryGetValue(key, out var value))
            {
                context.Input[key] = value;
            }
        }
    }

    private void RunPreliminaryDetermination(RuleContext context)
    {
        // Preliminary Medicaid: Income eligible + at least one category
        var incomeMedicaidEligible = context.Output.TryGetValue("Applicant Income Medicaid Eligible Indicator", out var mi)
            ? mi?.ToString() == "Y" : false;

        var hasEligibleMedicaidCategory = 
            context.Output.TryGetValue("Applicant Adult Group Category Indicator", out var ag) && ag?.ToString() == "Y" ||
            context.Output.TryGetValue("Applicant Pregnancy Category Indicator", out var pg) && pg?.ToString() == "Y" ||
            context.Output.TryGetValue("Applicant Parent Caretaker Category Indicator", out var pc) && pc?.ToString() == "Y" ||
            context.Output.TryGetValue("Applicant Child Category Indicator", out var ch) && ch?.ToString() == "Y";

        context.Input["Applicant Medicaid Prelim Indicator"] = 
            (incomeMedicaidEligible && hasEligibleMedicaidCategory) ? "Y" : "N";

        // Preliminary CHIP: Income eligible
        var incomeChipEligible = context.Output.TryGetValue("Applicant Income CHIP Eligible Indicator", out var ci)
            ? ci?.ToString() == "Y" : false;

        context.Input["Applicant CHIP Prelim Indicator"] = incomeChipEligible ? "Y" : "N";
    }

    private EligibilityResult BuildResult(int applicantId, RuleContext context)
    {
        var result = new EligibilityResult
        {
            ApplicantId = applicantId,
            DeterminationDate = context.CurrentDate,
            
            // Category determinations
            AdultGroupCategory = BuildCategoryDetermination(context, "Adult Group Category"),
            PregnancyCategory = BuildCategoryDetermination(context, "Pregnancy Category"),
            ParentCaretakerCategory = BuildCategoryDetermination(context, "Parent Caretaker Category"),
            ChildCategory = BuildCategoryDetermination(context, "Child Category"),
            
            // Income determinations
            MedicaidIncome = BuildIncomeDetermination(context, "Medicaid"),
            ChipIncome = BuildIncomeDetermination(context, "CHIP"),
            
            // Final determinations
            Medicaid = BuildFinalDetermination(context, "Medicaid"),
            Chip = BuildFinalDetermination(context, "CHIP"),
            
            // Additional info
            Fpl = GetOutputDecimal(context, "FPL"),
            CalculatedIncomeAsPercentOfFpl = GetOutputDecimal(context, "Calculated Income as Percentage of FPL"),
            CategoryUsedForMedicaid = GetOutputString(context, "Category Used to Calculate Medicaid Income"),
            CategoryUsedForChip = GetOutputString(context, "Category Used to Calculate CHIP Income"),
            AptcReferralIndicator = GetOutputString(context, "APTC Referral Indicator"),
            AptcReferralIneligibilityReason = GetOutputInt(context, "APTC Referral Ineligibility Reason")
        };

        return result;
    }

    private CategoryDetermination? BuildCategoryDetermination(RuleContext context, string categoryName)
    {
        var indicatorKey = $"Applicant {categoryName} Indicator";
        var dateKey = $"{categoryName} Determination Date";
        var reasonKey = $"{categoryName} Ineligibility Reason";

        if (!context.Output.ContainsKey(indicatorKey))
            return null;

        return new CategoryDetermination
        {
            Indicator = GetOutputString(context, indicatorKey) ?? "N",
            DeterminationDate = GetOutputDate(context, dateKey),
            IneligibilityReason = GetOutputInt(context, reasonKey) ?? 0
        };
    }

    private IncomeDetermination? BuildIncomeDetermination(RuleContext context, string program)
    {
        var indicatorKey = $"Applicant Income {program} Eligible Indicator";
        var dateKey = $"Income {program} Eligible Determination Date";
        var reasonKey = $"Income {program} Eligible Ineligibility Reason";
        var categoryKey = $"Category Used to Calculate {program} Income";
        var thresholdKey = $"FPL * Percentage {program}";

        if (!context.Output.ContainsKey(indicatorKey))
            return null;

        return new IncomeDetermination
        {
            EligibleIndicator = GetOutputString(context, indicatorKey) ?? "N",
            DeterminationDate = GetOutputDate(context, dateKey),
            IneligibilityReason = GetOutputInt(context, reasonKey) ?? 0,
            CategoryUsed = GetOutputString(context, categoryKey),
            ThresholdAmount = GetOutputDecimal(context, thresholdKey)
        };
    }

    private FinalDetermination? BuildFinalDetermination(RuleContext context, string program)
    {
        var indicatorKey = $"Applicant {program} Indicator";
        var dateKey = $"{program} Determination Date";
        var reasonKey = $"{program} Ineligibility Reason";

        if (!context.Output.ContainsKey(indicatorKey))
            return null;

        return new FinalDetermination
        {
            Indicator = GetOutputString(context, indicatorKey) ?? "N",
            DeterminationDate = GetOutputDate(context, dateKey),
            IneligibilityReason = GetOutputInt(context, reasonKey) ?? 0
        };
    }

    private string? GetOutputString(RuleContext context, string key)
    {
        return context.Output.TryGetValue(key, out var value) ? value?.ToString() : null;
    }

    private int? GetOutputInt(RuleContext context, string key)
    {
        if (context.Output.TryGetValue(key, out var value))
        {
            if (value is int intValue) return intValue;
            if (int.TryParse(value?.ToString(), out var parsed)) return parsed;
        }
        return null;
    }

    private decimal? GetOutputDecimal(RuleContext context, string key)
    {
        if (context.Output.TryGetValue(key, out var value))
        {
            if (value is decimal decValue) return decValue;
            if (decimal.TryParse(value?.ToString(), out var parsed)) return parsed;
        }
        return null;
    }

    private DateTime GetOutputDate(RuleContext context, string key)
    {
        if (context.Output.TryGetValue(key, out var value))
        {
            if (value is DateTime dateValue) return dateValue;
            if (DateTime.TryParse(value?.ToString(), out var parsed)) return parsed;
        }
        return context.CurrentDate;
    }
}
