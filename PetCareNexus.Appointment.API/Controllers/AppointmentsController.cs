// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for appointment operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Appointment.Application.DTOs;
using PetCareNexus.Appointment.Application.Services;

namespace PetCareNexus.Appointment.API.Controllers;

/// <summary>
/// API Controller for managing appointments.
/// This provides RESTful endpoints for creating, reading, updating, and deleting appointments.
/// Think of this as the "front desk" that handles all incoming requests about appointments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;
    private readonly ILogger<AppointmentsController> _logger;

    /// <summary>
    /// Creates a new instance of the Appointments controller.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="service">Service for appointment business logic</param>
    /// <param name="logger">Logger for tracking operations and errors</param>
    public AppointmentsController(IAppointmentService service, ILogger<AppointmentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets all appointments in the system.
    /// </summary>
    /// <param name="status">Optional: Filter by status (e.g., Scheduled, Completed)</param>
    /// <returns>List of all appointments</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll([FromQuery] string? status = null)
    {
        _logger.LogInformation("Getting all appointments (status: {Status})", status ?? "all");
        var appointments = await _service.GetAllAsync(status);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets a specific appointment by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the appointment</param>
    /// <returns>The appointment if found</returns>
    /// <response code="200">Returns the appointment</response>
    /// <response code="404">If the appointment is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting appointment with ID: {Id}", id);
        var appointment = await _service.GetByIdAsync(id);

        if (appointment == null)
        {
            _logger.LogWarning("Appointment with ID {Id} not found", id);
            return NotFound(new { message = $"Appointment with ID '{id}' not found." });
        }

        return Ok(appointment);
    }

    /// <summary>
    /// Gets appointments for a specific pet.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of appointments for the pet</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet("pet/{petId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByPetId(Guid petId)
    {
        _logger.LogInformation("Getting appointments for pet ID: {PetId}", petId);
        var appointments = await _service.GetByPetIdAsync(petId);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific owner.
    /// </summary>
    /// <param name="ownerId">The ID of the pet owner</param>
    /// <returns>List of appointments for the owner</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet("owner/{ownerId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByOwnerId(Guid ownerId)
    {
        _logger.LogInformation("Getting appointments for owner ID: {OwnerId}", ownerId);
        var appointments = await _service.GetByOwnerIdAsync(ownerId);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of appointments for the veterinarian</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet("veterinarian/{veterinarianId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByVeterinarianId(Guid veterinarianId)
    {
        _logger.LogInformation("Getting appointments for veterinarian ID: {VeterinarianId}", veterinarianId);
        var appointments = await _service.GetByVeterinarianIdAsync(veterinarianId);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific date.
    /// </summary>
    /// <param name="date">The date to retrieve appointments for</param>
    /// <returns>List of appointments for the specified date</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet("date/{date}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByDate(DateTime date)
    {
        _logger.LogInformation("Getting appointments for date: {Date}", date.ToShortDateString());
        var appointments = await _service.GetByDateAsync(date);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets appointments within a date range.
    /// </summary>
    /// <param name="startDate">The start date of the range</param>
    /// <param name="endDate">The end date of the range</param>
    /// <returns>List of appointments within the date range</returns>
    /// <response code="200">Returns the list of appointments</response>
    [HttpGet("date-range")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        _logger.LogInformation("Getting appointments from {StartDate} to {EndDate}", startDate.ToShortDateString(), endDate.ToShortDateString());
        var appointments = await _service.GetByDateRangeAsync(startDate, endDate);
        return Ok(appointments);
    }

    /// <summary>
    /// Creates a new appointment.
    /// </summary>
    /// <param name="createDto">The appointment information</param>
    /// <returns>The newly created appointment</returns>
    /// <response code="201">Returns the newly created appointment</response>
    /// <response code="400">If the data is invalid or there's a scheduling conflict</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto createDto)
    {
        _logger.LogInformation("Creating new appointment for pet ID: {PetId}", createDto.PetId);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created appointment with ID: {Id}", created.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create appointment: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing appointment's information.
    /// </summary>
    /// <param name="id">The ID of the appointment to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated appointment</returns>
    /// <response code="200">Returns the updated appointment</response>
    /// <response code="404">If the appointment is not found</response>
    /// <response code="400">If the data is invalid</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AppointmentDto>> Update(Guid id, [FromBody] UpdateAppointmentDto updateDto)
    {
        _logger.LogInformation("Updating appointment with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated appointment with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Appointment with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to update appointment: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deletes an appointment from the system.
    /// </summary>
    /// <param name="id">The ID of the appointment to delete</param>
    /// <returns>No content</returns>
    /// <response code="204">If the appointment was successfully deleted</response>
    /// <response code="404">If the appointment is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting appointment with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted appointment with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Appointment with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
