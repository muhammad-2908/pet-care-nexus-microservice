// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for medication operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Inventory.Application.DTOs;
using PetCareNexus.Inventory.Application.Services;

namespace PetCareNexus.Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MedicationsController : ControllerBase
{
    private readonly IMedicationService _service;
    private readonly ILogger<MedicationsController> _logger;

    public MedicationsController(IMedicationService service, ILogger<MedicationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MedicationDto>>> GetAll()
    {
        _logger.LogInformation("Retrieving all medications");
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MedicationDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving medication with ID: {Id}", id);
        var entity = await _service.GetByIdAsync(id);

        if (entity == null)
        {
            _logger.LogWarning("Medication with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(entity);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MedicationDto>> Create([FromBody] CreateMedicationDto createDto)
    {
        _logger.LogInformation("Creating new medication");

        try
        {
            var entity = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating medication");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MedicationDto>> Update(Guid id, [FromBody] UpdateMedicationDto updateDto)
    {
        _logger.LogInformation("Updating medication with ID: {Id}", id);

        try
        {
            var entity = await _service.UpdateAsync(id, updateDto);
            return Ok(entity);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Medication with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting medication with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Medication with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
