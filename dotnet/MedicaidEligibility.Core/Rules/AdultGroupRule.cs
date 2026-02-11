using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Adult Group Category determination rule.
/// Migrated from app/models/magi/adult_group.rb
/// 
/// Determines if an applicant qualifies for the Adult Group category under the ACA expansion.
/// Adults aged 19-64 who are not pregnant, not Medicare entitled, and have dependent children covered.
/// </summary>
public class AdultGroupRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var optionAdultGroup = context.Config.OptionAdultGroup;
        var applicantAge = context.GetValue<int>("Applicant Age");
        var pregnancyIndicator = context.GetValue<string>("Applicant Pregnancy Category Indicator");
        var medicareEntitled = context.GetValue<string>("Medicare Entitlement Indicator");
        var dependentChildCovered = context.GetValue<string>("Applicant Dependent Child Covered Indicator");

        // State does not offer Adult Group
        if (optionAdultGroup == "N")
        {
            context.SetOutput("Applicant Adult Group Category Indicator", "X");
            context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
            context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.StateDoesNotOfferCategory);
            return;
        }

        // Age requirement: must be 19-64
        if (applicantAge < 19 || applicantAge >= 65)
        {
            context.SetOutput("Applicant Adult Group Category Indicator", "N");
            context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
            context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.AgeRequirementNotMet);
            return;
        }

        // Cannot be pregnant (pregnancy has its own category)
        if (pregnancyIndicator == "Y")
        {
            context.SetOutput("Applicant Adult Group Category Indicator", "N");
            context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
            context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.PregnancyIneligible);
            return;
        }

        // Cannot be Medicare entitled
        if (medicareEntitled == "Y")
        {
            context.SetOutput("Applicant Adult Group Category Indicator", "N");
            context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
            context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.MedicareEntitled);
            return;
        }

        // Check dependent child coverage requirement
        if (dependentChildCovered == "N")
        {
            context.SetOutput("Applicant Adult Group Category Indicator", "N");
            context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
            context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.DependentChildNotCovered);
            return;
        }

        // All criteria met - eligible for Adult Group
        context.SetOutput("Applicant Adult Group Category Indicator", "Y");
        context.SetOutput("Adult Group Category Determination Date", context.CurrentDate);
        context.SetOutput("Adult Group Category Ineligibility Reason", IneligibilityReasons.Eligible);
    }
}
