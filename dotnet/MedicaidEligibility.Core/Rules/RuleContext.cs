using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Rules;

/// <summary>
/// Context for rule execution containing inputs, configuration, and outputs.
/// </summary>
public class RuleContext
{
    public StateConfiguration Config { get; }
    public SystemConfiguration SystemConfig { get; }
    public Dictionary<string, object> Input { get; }
    public Dictionary<string, object> Output { get; }
    public DateTime CurrentDate { get; }
    public int ApplicationYear { get; }

    public RuleContext(
        StateConfiguration config, 
        SystemConfiguration systemConfig,
        Dictionary<string, object> input, 
        DateTime? currentDate = null)
    {
        Config = config;
        SystemConfig = systemConfig;
        Input = input;
        Output = new Dictionary<string, object>();
        CurrentDate = currentDate ?? DateTime.UtcNow;
        ApplicationYear = Input.TryGetValue("Application Year", out var year) ? Convert.ToInt32(year) : CurrentDate.Year;
    }

    /// <summary>
    /// Get a value from input.
    /// </summary>
    public T GetValue<T>(string key)
    {
        if (Input.TryGetValue(key, out var value))
        {
            if (value is T typedValue)
                return typedValue;
            
            return (T)Convert.ChangeType(value, typeof(T));
        }
        return default!;
    }

    /// <summary>
    /// Get a value from input, returning null if not found.
    /// </summary>
    public T? GetValueOrDefault<T>(string key) where T : class
    {
        if (Input.TryGetValue(key, out var value))
        {
            return value as T;
        }
        return null;
    }

    /// <summary>
    /// Set an output value.
    /// </summary>
    public void SetOutput(string key, object value)
    {
        Output[key] = value;
    }

    /// <summary>
    /// Get calculated FPL for current household.
    /// </summary>
    public decimal GetFpl()
    {
        if (Input.TryGetValue("FPL", out var fpl))
            return Convert.ToDecimal(fpl);

        var household = GetValueOrDefault<MedicaidHousehold>("Medicaid Household");
        var householdSize = household?.HouseholdSize ?? 1;
        
        var fplConfig = FplConfigurationProvider.GetFplConfiguration(Config.StateCode, ApplicationYear);
        return fplConfig.GetFplForHouseholdSize(householdSize);
    }
}

/// <summary>
/// Base class for all rule sets in the eligibility determination engine.
/// </summary>
public abstract class Ruleset
{
    /// <summary>
    /// Execute the ruleset with the given context.
    /// </summary>
    public abstract void Run(RuleContext context);
}
