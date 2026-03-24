// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for veterinarian schedule operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Appointment.Application.DTOs;
using PetCareNexus.Appointment.Application.Services;

namespace PetCareNexus.Appointment.API.Controllers;

/// <summary>
/// API Controller for managing veterinarian schedules.
/// This provides RESTful endpoints for creating, reading, updating, and deleting vet schedules.
/// Think of this as the "front desk" that handles all incoming requests about vet availability.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VeterinarianSchedulesController : ControllerBase
{
    private readonly IVeterinarianScheduleService _service;
    private readonly ILogger<VeterinarianSchedulesController> _logger;

    /// <summary>
    /// Creates a new instance of the VeterinarianSchedules controller.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="service">Service for veterinarian schedule business logic</param>
    /// <param name="logger">Logger for tracking operations and errors</param>
    public VeterinarianSchedulesController(IVeterinarianScheduleService service, ILogger<VeterinarianSchedulesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets all veterinarian schedules in the system.
    /// </summary>
    /// <param name="availableOnly">Optional: If true, returns only available schedules</param>
    /// <returns>List of all veterinarian schedules</returns>
    /// <response code="200">Returns the list of schedules</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VeterinarianScheduleDto>>> GetAll([FromQuery] bool availableOnly = false)
    {
        _logger.LogInformation("Getting all veterinarian schedules (availableOnly: {AvailableOnly})", availableOnly);
        var schedules = await _service.GetAllAsync(availableOnly);
        return Ok(schedules);
    }

    /// <summary>
    /// Gets a specific veterinarian schedule by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the schedule</param>
    /// <returns>The schedule if found</returns>
    /// <response code="200">Returns the schedule</response>
    /// <response code="404">If the schedule is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeterinarianScheduleDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting veterinarian schedule with ID: {Id}", id);
        var schedule = await _service.GetByIdAsync(id);

        if (schedule == null)
        {
            _logger.LogWarning("Veterinarian schedule with ID {Id} not found", id);
            return NotFound(new { message = $"Veterinarian schedule with ID '{id}' not found." });
        }

        return Ok(schedule);
    }

    /// <summary>
    /// Gets schedules for a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of schedules for the veterinarian</returns>
    /// <response code="200">Returns the list of schedules</response>
    [HttpGet("veterinarian/{veterinarianId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VeterinarianScheduleDto>>> GetByVeterinarianId(Guid veterinarianId)
    {
        _logger.LogInformation("Getting schedules for veterinarian ID: {VeterinarianId}", veterinarianId);
        var schedules = await _service.GetByVeterinarianIdAsync(veterinarianId);
        return Ok(schedules);
    }

    /// <summary>
    /// Gets schedules for a specific day of the week.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week (0=Sunday, 6=Saturday)</param>
    /// <returns>List of schedules for the specified day</returns>
    /// <response code="200">Returns the list of schedules</response>
    /// <response code="400">If the day of week is invalid</response>
    [HttpGet("day/{dayOfWeek}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<VeterinarianScheduleDto>>> GetByDayOfWeek(int dayOfWeek)
    {
        _logger.LogInformation("Getting schedules for day of week: {DayOfWeek}", dayOfWeek);

        try
        {
            var schedules = await _service.GetByDayOfWeekAsync(dayOfWeek);
            return Ok(schedules);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid day of week: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Creates a new veterinarian schedule.
    /// </summary>
    /// <param name="createDto">The schedule information</param>
    /// <returns>The newly created schedule</returns>
    /// <response code="201">Returns the newly created schedule</response>
    /// <response code="400">If the data is invalid or schedule already exists</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VeterinarianScheduleDto>> Create([FromBody] CreateVeterinarianScheduleDto createDto)
    {
        _logger.LogInformation("Creating new veterinarian schedule for vet ID: {VeterinarianId}", createDto.VeterinarianId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created veterinarian schedule with ID: {Id}", created.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create veterinarian schedule: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid data for veterinarian schedule: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing veterinarian schedule's information.
    /// </summary>
    /// <param name="id">The ID of the schedule to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated schedule</returns>
    /// <response code="200">Returns the updated schedule</response>
    /// <response code="404">If the schedule is not found</response>
    /// <response code="400">If the data is invalid</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VeterinarianScheduleDto>> Update(Guid id, [FromBody] UpdateVeterinarianScheduleDto updateDto)
    {
        _logger.LogInformation("Updating veterinarian schedule with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated veterinarian schedule with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Veterinarian schedule with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to update veterinarian schedule: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deletes a veterinarian schedule from the system.
    /// </summary>
    /// <param name="id">The ID of the schedule to delete</param>
    /// <returns>No content</returns>
    /// <response code="204">If the schedule was successfully deleted</response>
    /// <response code="404">If the schedule is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting veterinarian schedule with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted veterinarian schedule with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Veterinarian schedule with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
