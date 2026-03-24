// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for prescription operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Application.Services;

namespace PetCareNexus.MedicalRecords.API.Controllers;

/// <summary>
/// API Controller for managing prescriptions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _service;
    private readonly ILogger<PrescriptionsController> _logger;

    public PrescriptionsController(IPrescriptionService service, ILogger<PrescriptionsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetAll()
    {
        _logger.LogInformation("Getting all prescriptions");
        var prescriptions = await _service.GetAllAsync();
        return Ok(prescriptions);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PrescriptionDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting prescription with ID: {Id}", id);
        var prescription = await _service.GetByIdAsync(id);

        if (prescription == null)
        {
            _logger.LogWarning("Prescription with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(prescription);
    }

    [HttpGet("examination/{examinationId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetByExaminationId(Guid examinationId)
    {
        _logger.LogInformation("Getting prescriptions for examination ID: {ExaminationId}", examinationId);
        var prescriptions = await _service.GetByExaminationIdAsync(examinationId);
        return Ok(prescriptions);
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetByStatus(string status)
    {
        _logger.LogInformation("Getting prescriptions with status: {Status}", status);
        var prescriptions = await _service.GetByStatusAsync(status);
        return Ok(prescriptions);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PrescriptionDto>> Create([FromBody] CreatePrescriptionDto createDto)
    {
        _logger.LogInformation("Creating new prescription for examination ID: {ExaminationId}", createDto.ExaminationId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created prescription with ID: {Id}", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create prescription");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PrescriptionDto>> Update(Guid id, [FromBody] UpdatePrescriptionDto updateDto)
    {
        _logger.LogInformation("Updating prescription with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated prescription with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Prescription with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting prescription with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted prescription with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Prescription with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
