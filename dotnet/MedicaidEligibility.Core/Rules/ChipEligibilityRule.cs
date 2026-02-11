using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Final CHIP eligibility determination rule.
/// Migrated from app/models/magi/chip_eligibility.rb
/// 
/// Makes the final CHIP (Children's Health Insurance Program) eligibility 
/// determination based on preliminary eligibility, incarceration status,
/// waiting period, and other factors.
/// </summary>
public class ChipEligibilityRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var incarcerated = context.GetValue<string>("Incarceration Status");
        var prelimIndicator = context.GetValue<string>("Applicant CHIP Prelim Indicator");
        var unbornChildIndicator = context.GetValue<string>("Applicant Unborn Child Indicator");
        var stateHealthBenefitsIndicator = context.GetValue<string>("Applicant State Health Benefits CHIP Indicator");
        var waitingPeriodIndicator = context.GetValue<string>("Applicant CHIP Waiting Period Satisfied Indicator");
        var targetedLowIncomeIndicator = context.GetValue<string>("Applicant CHIP Targeted Low Income Child Indicator");

        // Check for previous denial (may not always be set)
        var previouslyDenied = context.Input.TryGetValue("Previously Denied", out var pd)
            ? pd?.ToString() : null;

        // Previously denied applicants are not eligible
        if (previouslyDenied == "Y")
        {
            context.SetOutput("Applicant CHIP Indicator", "N");
            context.SetOutput("CHIP Determination Date", context.CurrentDate);
            context.SetOutput("CHIP Ineligibility Reason", IneligibilityReasons.PreviouslyDenied);
            return;
        }

        // Incarcerated individuals are not eligible for CHIP
        if (incarcerated == "Y")
        {
            context.SetOutput("Applicant CHIP Indicator", "N");
            context.SetOutput("CHIP Determination Date", context.CurrentDate);
            context.SetOutput("CHIP Ineligibility Reason", IneligibilityReasons.Incarcerated);
            return;
        }

        // Check eligibility conditions
        bool isEligible = false;

        // Path 1: CHIP preliminary eligible with state health benefits and waiting period satisfied
        if (prelimIndicator == "Y" &&
            (stateHealthBenefitsIndicator == "Y" || stateHealthBenefitsIndicator == "X") &&
            (waitingPeriodIndicator == "Y" || waitingPeriodIndicator == "X"))
        {
            isEligible = true;
        }

        // Path 2: Unborn child indicator
        if (unbornChildIndicator == "Y")
        {
            isEligible = true;
        }

        if (isEligible)
        {
            context.SetOutput("Applicant CHIP Indicator", "Y");
            context.SetOutput("CHIP Determination Date", context.CurrentDate);
            context.SetOutput("CHIP Ineligibility Reason", IneligibilityReasons.Eligible);
        }
        else
        {
            context.SetOutput("Applicant CHIP Indicator", "N");
            context.SetOutput("CHIP Determination Date", context.CurrentDate);
            context.SetOutput("CHIP Ineligibility Reason", IneligibilityReasons.ChipNotEligible);
            
            // Refer to APTC (marketplace)
            context.SetOutput("APTC Referral Indicator", "Y");
        }
    }
}
