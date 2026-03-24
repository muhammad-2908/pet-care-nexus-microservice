// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for treatment plan operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Application.Services;

namespace PetCareNexus.MedicalRecords.API.Controllers;

/// <summary>
/// API Controller for managing treatment plans.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TreatmentPlansController : ControllerBase
{
    private readonly ITreatmentPlanService _service;
    private readonly ILogger<TreatmentPlansController> _logger;

    public TreatmentPlansController(ITreatmentPlanService service, ILogger<TreatmentPlansController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TreatmentPlanDto>>> GetAll()
    {
        _logger.LogInformation("Getting all treatment plans");
        var plans = await _service.GetAllAsync();
        return Ok(plans);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TreatmentPlanDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting treatment plan with ID: {Id}", id);
        var plan = await _service.GetByIdAsync(id);

        if (plan == null)
        {
            _logger.LogWarning("Treatment plan with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(plan);
    }

    [HttpGet("examination/{examinationId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TreatmentPlanDto>>> GetByExaminationId(Guid examinationId)
    {
        _logger.LogInformation("Getting treatment plans for examination ID: {ExaminationId}", examinationId);
        var plans = await _service.GetByExaminationIdAsync(examinationId);
        return Ok(plans);
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TreatmentPlanDto>>> GetByStatus(string status)
    {
        _logger.LogInformation("Getting treatment plans with status: {Status}", status);
        var plans = await _service.GetByStatusAsync(status);
        return Ok(plans);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TreatmentPlanDto>> Create([FromBody] CreateTreatmentPlanDto createDto)
    {
        _logger.LogInformation("Creating new treatment plan for examination ID: {ExaminationId}", createDto.ExaminationId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created treatment plan with ID: {Id}", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create treatment plan");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TreatmentPlanDto>> Update(Guid id, [FromBody] UpdateTreatmentPlanDto updateDto)
    {
        _logger.LogInformation("Updating treatment plan with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated treatment plan with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Treatment plan with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting treatment plan with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted treatment plan with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Treatment plan with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
