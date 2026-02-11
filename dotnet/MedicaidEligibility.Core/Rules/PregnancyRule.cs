using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Pregnancy Category determination rule.
/// Migrated from app/models/magi/pregnant.rb
/// 
/// Determines if an applicant qualifies for the Pregnancy category.
/// Applicant must be pregnant or within the postpartum period.
/// </summary>
public class PregnancyRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var isPregnant = context.GetValue<string>("Applicant Pregnant Indicator");
        var isPostPartum = context.GetValue<string>("Applicant Post Partum Period Indicator");

        // Applicant is pregnant or in postpartum period
        if (isPregnant == "Y" || isPostPartum == "Y")
        {
            context.SetOutput("Applicant Pregnancy Category Indicator", "Y");
            context.SetOutput("Pregnancy Category Determination Date", context.CurrentDate);
            context.SetOutput("Pregnancy Category Ineligibility Reason", IneligibilityReasons.Eligible);
        }
        else
        {
            // Applicant is not pregnant and not in postpartum period
            context.SetOutput("Applicant Pregnancy Category Indicator", "N");
            context.SetOutput("Pregnancy Category Determination Date", context.CurrentDate);
            context.SetOutput("Pregnancy Category Ineligibility Reason", IneligibilityReasons.NotPregnant);
        }
    }
}
