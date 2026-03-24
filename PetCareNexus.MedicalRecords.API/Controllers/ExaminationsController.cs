// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for examination operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Application.Services;

namespace PetCareNexus.MedicalRecords.API.Controllers;

/// <summary>
/// API Controller for managing examinations.
/// This provides RESTful endpoints for creating, reading, updating, and deleting examinations.
/// Think of this as the "front desk" that handles all incoming requests about examinations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ExaminationsController : ControllerBase
{
    private readonly IExaminationService _service;
    private readonly ILogger<ExaminationsController> _logger;

    /// <summary>
    /// Creates a new instance of the Examinations controller.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="service">Service for examination business logic</param>
    /// <param name="logger">Logger for tracking operations and errors</param>
    public ExaminationsController(IExaminationService service, ILogger<ExaminationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets all examinations in the system.
    /// </summary>
    /// <returns>List of all examinations</returns>
    /// <response code="200">Returns the list of examinations</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExaminationDto>>> GetAll()
    {
        _logger.LogInformation("Getting all examinations");
        var examinations = await _service.GetAllAsync();
        return Ok(examinations);
    }

    /// <summary>
    /// Gets a specific examination by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the examination</param>
    /// <returns>The examination if found</returns>
    /// <response code="200">Returns the examination</response>
    /// <response code="404">If the examination is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExaminationDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting examination with ID: {Id}", id);
        var examination = await _service.GetByIdAsync(id);

        if (examination == null)
        {
            _logger.LogWarning("Examination with ID {Id} not found", id);
            return NotFound(new { message = $"Examination with ID '{id}' not found." });
        }

        return Ok(examination);
    }

    /// <summary>
    /// Gets all examinations for a specific pet.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of examinations for the pet</returns>
    /// <response code="200">Returns the list of examinations</response>
    [HttpGet("pet/{petId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExaminationDto>>> GetByPetId(Guid petId)
    {
        _logger.LogInformation("Getting examinations for pet ID: {PetId}", petId);
        var examinations = await _service.GetByPetIdAsync(petId);
        return Ok(examinations);
    }

    /// <summary>
    /// Gets all examinations performed by a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of examinations performed by the veterinarian</returns>
    /// <response code="200">Returns the list of examinations</response>
    [HttpGet("veterinarian/{veterinarianId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExaminationDto>>> GetByVeterinarianId(Guid veterinarianId)
    {
        _logger.LogInformation("Getting examinations for veterinarian ID: {VeterinarianId}", veterinarianId);
        var examinations = await _service.GetByVeterinarianIdAsync(veterinarianId);
        return Ok(examinations);
    }

    /// <summary>
    /// Gets the examination for a specific appointment.
    /// </summary>
    /// <param name="appointmentId">The ID of the appointment</param>
    /// <returns>The examination if found</returns>
    /// <response code="200">Returns the examination</response>
    /// <response code="404">If no examination exists for the appointment</response>
    [HttpGet("appointment/{appointmentId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExaminationDto>> GetByAppointmentId(Guid appointmentId)
    {
        _logger.LogInformation("Getting examination for appointment ID: {AppointmentId}", appointmentId);
        var examination = await _service.GetByAppointmentIdAsync(appointmentId);

        if (examination == null)
        {
            _logger.LogWarning("No examination found for appointment ID {AppointmentId}", appointmentId);
            return NotFound(new { message = $"No examination found for appointment '{appointmentId}'." });
        }

        return Ok(examination);
    }

    /// <summary>
    /// Creates a new examination.
    /// </summary>
    /// <param name="createDto">The examination information</param>
    /// <returns>The newly created examination</returns>
    /// <response code="201">Returns the newly created examination</response>
    /// <response code="400">If the data is invalid</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExaminationDto>> Create([FromBody] CreateExaminationDto createDto)
    {
        _logger.LogInformation("Creating new examination for pet ID: {PetId}", createDto.PetId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created examination with ID: {Id}", created.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create examination");
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing examination's information.
    /// </summary>
    /// <param name="id">The ID of the examination to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated examination</returns>
    /// <response code="200">Returns the updated examination</response>
    /// <response code="404">If the examination is not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExaminationDto>> Update(Guid id, [FromBody] UpdateExaminationDto updateDto)
    {
        _logger.LogInformation("Updating examination with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated examination with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Examination with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deletes an examination from the system.
    /// </summary>
    /// <param name="id">The ID of the examination to delete</param>
    /// <returns>No content</returns>
    /// <response code="204">If the examination was successfully deleted</response>
    /// <response code="404">If the examination is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting examination with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted examination with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Examination with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
