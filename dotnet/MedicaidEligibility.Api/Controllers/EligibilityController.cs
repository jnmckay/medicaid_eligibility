using Microsoft.AspNetCore.Mvc;
using MedicaidEligibility.Api.Models;
using MedicaidEligibility.Core.Domain;
using MedicaidEligibility.Core.Services;

namespace MedicaidEligibility.Api.Controllers;

/// <summary>
/// API controller for Medicaid/CHIP eligibility determinations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EligibilityController : ControllerBase
{
    private readonly EligibilityService _eligibilityService;
    private readonly ILogger<EligibilityController> _logger;

    public EligibilityController(
        EligibilityService eligibilityService,
        ILogger<EligibilityController> logger)
    {
        _eligibilityService = eligibilityService;
        _logger = logger;
    }

    /// <summary>
    /// Determine Medicaid/CHIP eligibility for an applicant.
    /// </summary>
    /// <param name="request">Eligibility determination request</param>
    /// <returns>Eligibility determination result</returns>
    /// <response code="200">Returns the eligibility determination</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="500">If an error occurs during determination</response>
    [HttpPost("determine")]
    [ProducesResponseType(typeof(EligibilityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public IActionResult DetermineEligibility([FromBody] EligibilityRequestDto request)
    {
        try
        {
            // Validate request
            if (request.Applicant == null)
            {
                return BadRequest(new ProblemDetails 
                { 
                    Title = "Invalid Request",
                    Detail = "Applicant information is required" 
                });
            }

            if (request.Household == null || request.Household.HouseholdSize < 1)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = "Valid household information is required"
                });
            }

            _logger.LogInformation(
                "Processing eligibility determination for applicant {ApplicantId}, State: {State}, Year: {Year}",
                request.Applicant.PersonId,
                request.StateCode ?? request.Applicant.StateCode,
                request.ApplicationYear ?? DateTime.UtcNow.Year);

            // Map DTO to domain model
            var eligibilityRequest = MapToServiceRequest(request);

            // Run eligibility determination
            var result = _eligibilityService.DetermineEligibility(eligibilityRequest);

            // Map result to response DTO
            var response = MapToResponseDto(result);

            _logger.LogInformation(
                "Eligibility determination complete for applicant {ApplicantId}: Medicaid={MedicaidEligible}, CHIP={ChipEligible}",
                result.ApplicantId,
                result.Medicaid?.Indicator == "Y",
                result.Chip?.Indicator == "Y");

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during eligibility determination");
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An error occurred while processing the eligibility determination"
            });
        }
    }

    /// <summary>
    /// Get supported states and their configurations.
    /// </summary>
    [HttpGet("states")]
    [ProducesResponseType(typeof(IEnumerable<StateInfoDto>), StatusCodes.Status200OK)]
    public IActionResult GetSupportedStates()
    {
        var states = new List<StateInfoDto>
        {
            new StateInfoDto 
            { 
                StateCode = "CA", 
                StateName = "California",
                Description = "Medi-Cal with expanded coverage",
                MedicaidThresholds = new ThresholdSummaryDto
                {
                    AdultGroupPercentFpl = 138,
                    PregnancyPercentFpl = 213,
                    ChildPercentFpl = 266
                }
            },
            new StateInfoDto 
            { 
                StateCode = "default", 
                StateName = "Default",
                Description = "Default federal minimums",
                MedicaidThresholds = new ThresholdSummaryDto
                {
                    AdultGroupPercentFpl = 100,
                    PregnancyPercentFpl = 100,
                    ChildPercentFpl = 100
                }
            }
        };

        return Ok(states);
    }

    /// <summary>
    /// Get current Federal Poverty Level values.
    /// </summary>
    /// <param name="year">Year for FPL values (default: current year)</param>
    /// <param name="state">State code for state-specific FPL (AK, HI have different values)</param>
    [HttpGet("fpl")]
    [ProducesResponseType(typeof(FplResponseDto), StatusCodes.Status200OK)]
    public IActionResult GetFpl([FromQuery] int? year, [FromQuery] string? state)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;
        var stateCode = state ?? "default";
        
        var fplConfig = Core.Configuration.FplConfigurationProvider.GetFplConfiguration(stateCode, targetYear);
        
        var response = new FplResponseDto
        {
            Year = targetYear,
            State = stateCode.ToUpperInvariant(),
            BaseFpl = fplConfig.BaseFpl,
            FplPerPerson = fplConfig.FplPerPerson,
            FplByHouseholdSize = Enumerable.Range(1, 8)
                .ToDictionary(
                    size => size, 
                    size => fplConfig.GetFplForHouseholdSize(size))
        };

        return Ok(response);
    }

    private EligibilityRequest MapToServiceRequest(EligibilityRequestDto dto)
    {
        var applicant = new Applicant
        {
            PersonId = dto.Applicant.PersonId,
            Age = dto.Applicant.Age,
            StateCode = dto.Applicant.StateCode,
            ApplicationYear = dto.ApplicationYear ?? DateTime.UtcNow.Year,
            IsPregnant = dto.Applicant.IsPregnant,
            IsPostPartum = dto.Applicant.IsPostPartum,
            IsMedicareEntitled = dto.Applicant.IsMedicareEntitled,
            IsIncarcerated = dto.Applicant.IsIncarcerated,
            PreviouslyDenied = dto.Applicant.PreviouslyDenied
        };

        var household = new MedicaidHousehold
        {
            PrimaryApplicantId = dto.Applicant.PersonId,
            StateCode = dto.StateCode ?? dto.Applicant.StateCode,
            ApplicationYear = dto.ApplicationYear ?? DateTime.UtcNow.Year,
            CalculatedIncome = dto.Household.CalculatedIncome,
            Members = Enumerable.Range(1, dto.Household.HouseholdSize)
                .Select(i => new HouseholdMember { PersonId = i, IsApplicant = i == 1 })
                .ToList()
        };

        var qualifiedChildren = dto.QualifiedChildren?.Select(c => new QualifiedChildInfo
        {
            PersonId = c.PersonId,
            DependentAgeIndicator = c.DependentAgeIndicator,
            RelationshipIndicator = c.RelationshipIndicator,
            DeprivedChildIndicator = c.DeprivedChildIndicator
        }).ToList();

        return new EligibilityRequest
        {
            Applicant = applicant,
            Household = household,
            QualifiedChildren = qualifiedChildren,
            StateCode = dto.StateCode ?? dto.Applicant.StateCode,
            ApplicationYear = dto.ApplicationYear
        };
    }

    private EligibilityResponseDto MapToResponseDto(EligibilityResult result)
    {
        return new EligibilityResponseDto
        {
            ApplicantId = result.ApplicantId,
            DeterminationDate = result.DeterminationDate,
            Medicaid = result.Medicaid != null ? new DeterminationResultDto
            {
                IsEligible = result.Medicaid.Indicator == "Y",
                DeterminationDate = result.Medicaid.DeterminationDate,
                IneligibilityReasonCode = result.Medicaid.Indicator != "Y" 
                    ? result.Medicaid.IneligibilityReason : null,
                IneligibilityReasonDescription = result.Medicaid.Indicator != "Y"
                    ? GetReasonDescription(result.Medicaid.IneligibilityReason) : null
            } : null,
            Chip = result.Chip != null ? new DeterminationResultDto
            {
                IsEligible = result.Chip.Indicator == "Y",
                DeterminationDate = result.Chip.DeterminationDate,
                IneligibilityReasonCode = result.Chip.Indicator != "Y"
                    ? result.Chip.IneligibilityReason : null,
                IneligibilityReasonDescription = result.Chip.Indicator != "Y"
                    ? GetReasonDescription(result.Chip.IneligibilityReason) : null
            } : null,
            Categories = new CategoryEligibilityDto
            {
                AdultGroup = MapCategoryDetail(result.AdultGroupCategory),
                Pregnancy = MapCategoryDetail(result.PregnancyCategory),
                ParentCaretaker = MapCategoryDetail(result.ParentCaretakerCategory),
                Child = MapCategoryDetail(result.ChildCategory)
            },
            Income = new IncomeEligibilityDto
            {
                FederalPovertyLevel = result.Fpl,
                IncomeAsPercentOfFpl = result.CalculatedIncomeAsPercentOfFpl,
                CategoryUsedForMedicaid = result.CategoryUsedForMedicaid,
                CategoryUsedForChip = result.CategoryUsedForChip,
                MedicaidThreshold = result.MedicaidIncome?.ThresholdAmount,
                ChipThreshold = result.ChipIncome?.ThresholdAmount,
                MedicaidIncomeEligible = result.MedicaidIncome?.EligibleIndicator == "Y",
                ChipIncomeEligible = result.ChipIncome?.EligibleIndicator == "Y"
            },
            AptcReferral = result.AptcReferralIndicator == "Y"
        };
    }

    private CategoryDetailDto? MapCategoryDetail(CategoryDetermination? category)
    {
        if (category == null) return null;
        return new CategoryDetailDto
        {
            IsEligible = category.Indicator == "Y",
            ReasonCode = category.Indicator != "Y" ? category.IneligibilityReason : null
        };
    }

    private string GetReasonDescription(int reasonCode)
    {
        return reasonCode switch
        {
            999 => "Eligible",
            106 => "Not eligible for Medicaid",
            107 => "Not eligible for CHIP",
            115 => "Age exceeds child threshold",
            117 => "Medicare entitled",
            122 => "Pregnancy category applies instead",
            123 => "Previously denied or age requirement not met",
            124 => "Not pregnant",
            146 => "No qualified children",
            394 => "Age exceeds young adult threshold",
            401 => "No eligible category",
            402 => "Income exceeds threshold",
            405 => "Incarcerated",
            406 => "APTC referral not needed",
            411 => "Dependent child not covered",
            555 => "State does not offer this category",
            _ => $"Reason code: {reasonCode}"
        };
    }
}

public class StateInfoDto
{
    public string StateCode { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ThresholdSummaryDto? MedicaidThresholds { get; set; }
}

public class ThresholdSummaryDto
{
    public int? AdultGroupPercentFpl { get; set; }
    public int? PregnancyPercentFpl { get; set; }
    public int? ChildPercentFpl { get; set; }
}

public class FplResponseDto
{
    public int Year { get; set; }
    public string State { get; set; } = string.Empty;
    public int BaseFpl { get; set; }
    public int FplPerPerson { get; set; }
    public Dictionary<int, decimal> FplByHouseholdSize { get; set; } = new();
}
