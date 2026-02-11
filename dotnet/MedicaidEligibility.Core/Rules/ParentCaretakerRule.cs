using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Parent Caretaker Relative Category determination rule.
/// Migrated from app/models/magi/parent_caretaker_relative.rb
/// 
/// Determines if an applicant qualifies as a parent or caretaker relative
/// based on having qualified children in their care.
/// </summary>
public class ParentCaretakerRule : Ruleset
{
    public override void Run(RuleContext context)
    {
        var qualifiedChildren = context.GetValueOrDefault<List<Dictionary<string, object>>>("Qualified Children List")
            ?? new List<Dictionary<string, object>>();
        
        var applicantAge = context.GetValue<int>("Applicant Age");
        var childAgeThreshold = context.SystemConfig.ChildAgeThreshold;

        // If applicant is under child age threshold, they cannot be a caretaker
        if (applicantAge < childAgeThreshold)
        {
            context.SetOutput("Applicant Parent Caretaker Category Indicator", "N");
            context.SetOutput("Parent Caretaker Category Determination Date", context.CurrentDate);
            context.SetOutput("Parent Caretaker Category Ineligibility Reason", IneligibilityReasons.NoQualifiedChildren);
            return;
        }

        // Check if qualified children list is provided and not empty
        if (qualifiedChildren.Count > 0)
        {
            // Filter for children that meet all criteria
            var meetingCriteria = qualifiedChildren.Where(child =>
                GetStringValue(child, "Child of Caretaker Dependent Age Indicator") == "Y" &&
                GetStringValue(child, "Child of Caretaker Relationship Indicator") == "Y" &&
                (GetStringValue(child, "Child of Caretaker Deprived Child Indicator") == "Y" ||
                 GetStringValue(child, "Child of Caretaker Deprived Child Indicator") == "X")
            ).ToList();

            if (meetingCriteria.Count > 0)
            {
                context.SetOutput("Applicant Parent Caretaker Category Indicator", "Y");
                context.SetOutput("Parent Caretaker Category Determination Date", context.CurrentDate);
                context.SetOutput("Parent Caretaker Category Ineligibility Reason", IneligibilityReasons.Eligible);
                context.SetOutput("Qualified Children List", meetingCriteria);
                return;
            }
        }

        // No qualified children
        context.SetOutput("Applicant Parent Caretaker Category Indicator", "N");
        context.SetOutput("Parent Caretaker Category Determination Date", context.CurrentDate);
        context.SetOutput("Parent Caretaker Category Ineligibility Reason", IneligibilityReasons.NoQualifiedChildren);
        context.SetOutput("Qualified Children List", new List<Dictionary<string, object>>());
    }

    private static string GetStringValue(Dictionary<string, object> dict, string key)
    {
        if (dict.TryGetValue(key, out var value))
        {
            return value?.ToString() ?? string.Empty;
        }
        return string.Empty;
    }
}
