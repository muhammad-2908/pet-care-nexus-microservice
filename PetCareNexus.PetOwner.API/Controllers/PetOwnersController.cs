// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for pet owner operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.PetOwner.Application.DTOs;
using PetCareNexus.PetOwner.Application.Services;

namespace PetCareNexus.PetOwner.API.Controllers;

/// <summary>
/// API Controller for managing pet owners.
/// This provides RESTful endpoints for creating, reading, updating, and deleting pet owners.
/// Think of this as the "front desk" that handles all incoming requests about pet owners.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PetOwnersController : ControllerBase
{
    private readonly IPetOwnerService _service;
    private readonly ILogger<PetOwnersController> _logger;

    /// <summary>
    /// Creates a new instance of the PetOwners controller.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="service">Service for pet owner business logic</param>
    /// <param name="logger">Logger for tracking operations and errors</param>
    public PetOwnersController(IPetOwnerService service, ILogger<PetOwnersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets all pet owners in the system.
    /// </summary>
    /// <param name="activeOnly">Optional: If true, returns only active owners</param>
    /// <returns>List of all pet owners</returns>
    /// <response code="200">Returns the list of pet owners</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetOwnerDto>>> GetAll([FromQuery] bool activeOnly = false)
    {
        _logger.LogInformation("Getting all pet owners (activeOnly: {ActiveOnly})", activeOnly);
        var owners = await _service.GetAllAsync(activeOnly);
        return Ok(owners);
    }

    /// <summary>
    /// Gets a specific pet owner by their ID.
    /// </summary>
    /// <param name="id">The unique identifier of the pet owner</param>
    /// <returns>The pet owner if found</returns>
    /// <response code="200">Returns the pet owner</response>
    /// <response code="404">If the pet owner is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetOwnerDto>> GetById(Guid id)
    {
        _logger.LogInformation("Getting pet owner with ID: {Id}", id);
        var owner = await _service.GetByIdAsync(id);

        if (owner == null)
        {
            _logger.LogWarning("Pet owner with ID {Id} not found", id);
            return NotFound(new { message = $"Pet owner with ID '{id}' not found." });
        }

        return Ok(owner);
    }

    /// <summary>
    /// Searches for pet owners by name, email, or phone number.
    /// </summary>
    /// <param name="term">The search term to look for</param>
    /// <returns>List of matching pet owners</returns>
    /// <response code="200">Returns the list of matching pet owners</response>
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetOwnerDto>>> Search([FromQuery] string term)
    {
        _logger.LogInformation("Searching for pet owners with term: {Term}", term);
        var owners = await _service.SearchAsync(term);
        return Ok(owners);
    }

    /// <summary>
    /// Creates a new pet owner.
    /// </summary>
    /// <param name="createDto">The pet owner information</param>
    /// <returns>The newly created pet owner</returns>
    /// <response code="201">Returns the newly created pet owner</response>
    /// <response code="400">If the data is invalid or email already exists</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PetOwnerDto>> Create([FromBody] CreatePetOwnerDto createDto)
    {
        _logger.LogInformation("Creating new pet owner: {Email}", createDto.Email);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created pet owner with ID: {Id}", created.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create pet owner: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing pet owner's information.
    /// </summary>
    /// <param name="id">The ID of the pet owner to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated pet owner</returns>
    /// <response code="200">Returns the updated pet owner</response>
    /// <response code="404">If the pet owner is not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetOwnerDto>> Update(Guid id, [FromBody] UpdatePetOwnerDto updateDto)
    {
        _logger.LogInformation("Updating pet owner with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated pet owner with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Pet owner with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deletes a pet owner from the system.
    /// </summary>
    /// <param name="id">The ID of the pet owner to delete</param>
    /// <returns>No content</returns>
    /// <response code="204">If the pet owner was successfully deleted</response>
    /// <response code="404">If the pet owner is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting pet owner with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted pet owner with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Pet owner with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
