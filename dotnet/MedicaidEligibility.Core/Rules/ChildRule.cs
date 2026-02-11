using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Child Category determination rule.
/// Migrated from app/models/magi/child.rb
/// 
/// Determines if an applicant qualifies for the Child category.
/// Based on age thresholds which may vary by state (Young Adult options).
/// </summary>
public class ChildRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var applicantAge = context.GetValue<int>("Applicant Age");
        var childAgeThreshold = context.SystemConfig.ChildAgeThreshold;
        var optionYoungAdults = context.Config.OptionYoungAdults;
        var youngAdultAgeThreshold = context.Config.YoungAdultAgeThreshold;

        // Child is under the standard age threshold (typically 19)
        if (applicantAge < childAgeThreshold)
        {
            context.SetOutput("Applicant Child Category Indicator", "Y");
            context.SetOutput("Child Category Determination Date", context.CurrentDate);
            context.SetOutput("Child Category Ineligibility Reason", IneligibilityReasons.Eligible);
            return;
        }

        // State does not cover young adults - child is over standard threshold
        if (optionYoungAdults == "N")
        {
            context.SetOutput("Applicant Child Category Indicator", "N");
            context.SetOutput("Child Category Determination Date", context.CurrentDate);
            context.SetOutput("Child Category Ineligibility Reason", IneligibilityReasons.ChildAgeExceeded);
            return;
        }

        // State covers young adults - check against young adult threshold
        if (applicantAge < youngAdultAgeThreshold)
        {
            context.SetOutput("Applicant Child Category Indicator", "Y");
            context.SetOutput("Child Category Determination Date", context.CurrentDate);
            context.SetOutput("Child Category Ineligibility Reason", IneligibilityReasons.Eligible);
            return;
        }

        // Child is older than young adult age limit
        context.SetOutput("Applicant Child Category Indicator", "N");
        context.SetOutput("Child Category Determination Date", context.CurrentDate);
        context.SetOutput("Child Category Ineligibility Reason", IneligibilityReasons.YoungAdultAgeExceeded);
    }
}
