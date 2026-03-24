// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for diagnosis operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Application.Services;

namespace PetCareNexus.MedicalRecords.API.Controllers;

/// <summary>
/// API Controller for managing diagnoses.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DiagnosesController : ControllerBase
{
    private readonly IDiagnosisService _service;
    private readonly ILogger<DiagnosesController> _logger;

    public DiagnosesController(IDiagnosisService service, ILogger<DiagnosesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DiagnosisDto>>> GetAll()
    {
        _logger.LogInformation("Getting all diagnoses");
        var diagnoses = await _service.GetAllAsync();
        return Ok(diagnoses);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiagnosisDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting diagnosis with ID: {Id}", id);
        var diagnosis = await _service.GetByIdAsync(id);

        if (diagnosis == null)
        {
            _logger.LogWarning("Diagnosis with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(diagnosis);
    }

    [HttpGet("examination/{examinationId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DiagnosisDto>>> GetByExaminationId(Guid examinationId)
    {
        _logger.LogInformation("Getting diagnoses for examination ID: {ExaminationId}", examinationId);
        var diagnoses = await _service.GetByExaminationIdAsync(examinationId);
        return Ok(diagnoses);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DiagnosisDto>> Create([FromBody] CreateDiagnosisDto createDto)
    {
        _logger.LogInformation("Creating new diagnosis for examination ID: {ExaminationId}", createDto.ExaminationId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created diagnosis with ID: {Id}", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create diagnosis");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiagnosisDto>> Update(Guid id, [FromBody] UpdateDiagnosisDto updateDto)
    {
        _logger.LogInformation("Updating diagnosis with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated diagnosis with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Diagnosis with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting diagnosis with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted diagnosis with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Diagnosis with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
