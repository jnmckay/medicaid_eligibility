using MedicaidEligibility.Core.Domain;

namespace MedicaidEligibility.Core.Configuration;

/// <summary>
/// Provider for Federal Poverty Level (FPL) configurations.
/// Contains FPL data from 2013-2026 for all applicable regions.
/// </summary>
public static class FplConfigurationProvider
{
    /// <summary>
    /// Default (48 contiguous states and DC) FPL values by year.
    /// Source: HHS ASPE (https://aspe.hhs.gov/poverty-guidelines)
    /// </summary>
    public static Dictionary<string, FplConfiguration> GetDefaultFplConfigurations()
    {
        return new Dictionary<string, FplConfiguration>
        {
            // Historical years (retained from original)
            ["2013"] = new FplConfiguration { BaseFpl = 11490, FplPerPerson = 4020 },
            ["2014"] = new FplConfiguration { BaseFpl = 11670, FplPerPerson = 4060 },
            ["2015"] = new FplConfiguration { BaseFpl = 11770, FplPerPerson = 4160 },
            ["2016"] = new FplConfiguration
            {
                FplByHouseholdSize = new List<int> { 11880, 16020, 20160, 24300, 28440, 32580, 36730, 40890 },
                FplPerExtraPerson = 4160
            },
            ["2017"] = new FplConfiguration { BaseFpl = 12060, FplPerPerson = 4180 },
            ["2018"] = new FplConfiguration { BaseFpl = 12140, FplPerPerson = 4320 },
            ["2019"] = new FplConfiguration { BaseFpl = 12490, FplPerPerson = 4420 },
            ["2020"] = new FplConfiguration { BaseFpl = 12760, FplPerPerson = 4480 },
            ["2021"] = new FplConfiguration { BaseFpl = 12880, FplPerPerson = 4540 },
            
            // Current years (2022-2026) - Updated FPL values
            ["2022"] = new FplConfiguration { BaseFpl = 13590, FplPerPerson = 4720 },
            ["2023"] = new FplConfiguration { BaseFpl = 14580, FplPerPerson = 5140 },
            ["2024"] = new FplConfiguration { BaseFpl = 15060, FplPerPerson = 5380 },
            ["2025"] = new FplConfiguration { BaseFpl = 15650, FplPerPerson = 5580 },
            ["2026"] = new FplConfiguration { BaseFpl = 16240, FplPerPerson = 5780 }
        };
    }

    /// <summary>
    /// Alaska FPL values by year (higher due to cost of living).
    /// </summary>
    public static Dictionary<string, FplConfiguration> GetAlaskaFplConfigurations()
    {
        return new Dictionary<string, FplConfiguration>
        {
            ["2013"] = new FplConfiguration { BaseFpl = 14350, FplPerPerson = 5030 },
            ["2014"] = new FplConfiguration { BaseFpl = 14580, FplPerPerson = 5080 },
            ["2015"] = new FplConfiguration { BaseFpl = 14720, FplPerPerson = 5200 },
            ["2016"] = new FplConfiguration
            {
                FplByHouseholdSize = new List<int> { 14840, 20020, 25200, 30380, 35560, 40740, 45920, 51120 },
                FplPerExtraPerson = 5200
            },
            ["2017"] = new FplConfiguration { BaseFpl = 15060, FplPerPerson = 5230 },
            ["2018"] = new FplConfiguration { BaseFpl = 15180, FplPerPerson = 5400 },
            ["2019"] = new FplConfiguration { BaseFpl = 15600, FplPerPerson = 5530 },
            ["2020"] = new FplConfiguration { BaseFpl = 15950, FplPerPerson = 5600 },
            ["2021"] = new FplConfiguration { BaseFpl = 16090, FplPerPerson = 5680 },
            
            // Current years (2022-2026)
            ["2022"] = new FplConfiguration { BaseFpl = 16990, FplPerPerson = 5900 },
            ["2023"] = new FplConfiguration { BaseFpl = 18210, FplPerPerson = 6430 },
            ["2024"] = new FplConfiguration { BaseFpl = 18810, FplPerPerson = 6730 },
            ["2025"] = new FplConfiguration { BaseFpl = 19560, FplPerPerson = 6980 },
            ["2026"] = new FplConfiguration { BaseFpl = 20300, FplPerPerson = 7230 }
        };
    }

    /// <summary>
    /// Hawaii FPL values by year (higher due to cost of living).
    /// </summary>
    public static Dictionary<string, FplConfiguration> GetHawaiiFplConfigurations()
    {
        return new Dictionary<string, FplConfiguration>
        {
            ["2013"] = new FplConfiguration { BaseFpl = 13230, FplPerPerson = 4620 },
            ["2014"] = new FplConfiguration { BaseFpl = 13420, FplPerPerson = 4670 },
            ["2015"] = new FplConfiguration { BaseFpl = 13550, FplPerPerson = 4780 },
            ["2016"] = new FplConfiguration
            {
                FplByHouseholdSize = new List<int> { 13670, 18430, 23190, 27950, 32710, 37470, 42230, 47010 },
                FplPerExtraPerson = 4780
            },
            ["2017"] = new FplConfiguration { BaseFpl = 13860, FplPerPerson = 4810 },
            ["2018"] = new FplConfiguration { BaseFpl = 13960, FplPerPerson = 4970 },
            ["2019"] = new FplConfiguration { BaseFpl = 14380, FplPerPerson = 5080 },
            ["2020"] = new FplConfiguration { BaseFpl = 14680, FplPerPerson = 5150 },
            ["2021"] = new FplConfiguration { BaseFpl = 14820, FplPerPerson = 5220 },
            
            // Current years (2022-2026)
            ["2022"] = new FplConfiguration { BaseFpl = 15630, FplPerPerson = 5430 },
            ["2023"] = new FplConfiguration { BaseFpl = 16770, FplPerPerson = 5910 },
            ["2024"] = new FplConfiguration { BaseFpl = 17320, FplPerPerson = 6190 },
            ["2025"] = new FplConfiguration { BaseFpl = 18010, FplPerPerson = 6420 },
            ["2026"] = new FplConfiguration { BaseFpl = 18680, FplPerPerson = 6650 }
        };
    }

    /// <summary>
    /// Get FPL configuration for a specific state and year.
    /// </summary>
    public static FplConfiguration GetFplConfiguration(string stateCode, int year)
    {
        var yearKey = year.ToString();
        Dictionary<string, FplConfiguration> fplData;

        fplData = stateCode.ToUpperInvariant() switch
        {
            "AK" => GetAlaskaFplConfigurations(),
            "HI" => GetHawaiiFplConfigurations(),
            _ => GetDefaultFplConfigurations()
        };

        if (fplData.TryGetValue(yearKey, out var config))
        {
            return config;
        }

        // Fall back to most recent year if requested year not available
        var availableYears = fplData.Keys.Select(int.Parse).OrderByDescending(y => y).ToList();
        var closestYear = availableYears.FirstOrDefault(y => y <= year);
        if (closestYear > 0)
        {
            return fplData[closestYear.ToString()];
        }

        // Last resort: use latest available year
        return fplData[availableYears.First().ToString()];
    }
}
