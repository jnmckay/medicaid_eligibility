using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Final Medicaid eligibility determination rule.
/// Migrated from app/models/magi/medicaid_eligibility.rb
/// 
/// Makes the final Medicaid eligibility determination based on preliminary
/// eligibility and other factors like previous denial.
/// </summary>
public class MedicaidEligibilityRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var prelimIndicator = context.GetValue<string>("Applicant Medicaid Prelim Indicator");
        
        // Check for previous denial (may not always be set)
        var previouslyDenied = context.Input.TryGetValue("Previously Denied", out var pd) 
            ? pd?.ToString() : null;

        // Previously denied applicants are not eligible
        if (previouslyDenied == "Y")
        {
            context.SetOutput("Applicant Medicaid Indicator", "N");
            context.SetOutput("Medicaid Determination Date", context.CurrentDate);
            context.SetOutput("Medicaid Ineligibility Reason", IneligibilityReasons.PreviouslyDenied);
            return;
        }

        // Check preliminary eligibility
        if (prelimIndicator == "Y")
        {
            // Eligible for Medicaid
            context.SetOutput("Applicant Medicaid Indicator", "Y");
            context.SetOutput("Medicaid Determination Date", context.CurrentDate);
            context.SetOutput("Medicaid Ineligibility Reason", IneligibilityReasons.Eligible);
            
            // No APTC referral needed - already eligible for Medicaid
            context.SetOutput("APTC Referral Indicator", "N");
            context.SetOutput("APTC Referral Ineligibility Reason", IneligibilityReasons.AptcReferralNotNeeded);
        }
        else
        {
            // Not eligible for Medicaid
            context.SetOutput("Applicant Medicaid Indicator", "N");
            context.SetOutput("Medicaid Determination Date", context.CurrentDate);
            context.SetOutput("Medicaid Ineligibility Reason", IneligibilityReasons.NotEligible);
            
            // Refer to APTC (marketplace)
            context.SetOutput("APTC Referral Indicator", "Y");
        }
    }
}
