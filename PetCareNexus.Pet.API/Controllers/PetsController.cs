// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for pet operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Pet.Application.DTOs;
using PetCareNexus.Pet.Application.Services;

namespace PetCareNexus.Pet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PetsController : ControllerBase
{
    private readonly IPetService _service;
    private readonly ILogger<PetsController> _logger;

    public PetsController(IPetService service, ILogger<PetsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetDto>>> GetAll([FromQuery] bool activeOnly = false)
    {
        _logger.LogInformation("Getting all pets (activeOnly: {ActiveOnly})", activeOnly);
        var pets = await _service.GetAllAsync(activeOnly);
        return Ok(pets);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetDto>> GetById(Guid id, [FromQuery] bool includeRelated = false)
    {
        _logger.LogInformation("Getting pet with ID: {Id}", id);
        var pet = await _service.GetByIdAsync(id, includeRelated);

        if (pet == null)
        {
            _logger.LogWarning("Pet with ID {Id} not found", id);
            return NotFound(new { message = $"Pet with ID '{id}' not found." });
        }

        return Ok(pet);
    }

    [HttpGet("owner/{ownerId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetDto>>> GetByOwnerId(Guid ownerId, [FromQuery] bool activeOnly = true)
    {
        _logger.LogInformation("Getting pets for owner: {OwnerId}", ownerId);
        var pets = await _service.GetByOwnerIdAsync(ownerId, activeOnly);
        return Ok(pets);
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetDto>>> Search([FromQuery] string term)
    {
        _logger.LogInformation("Searching for pets with term: {Term}", term);
        var pets = await _service.SearchAsync(term);
        return Ok(pets);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PetDto>> Create([FromBody] CreatePetDto createDto)
    {
        _logger.LogInformation("Creating new pet: {Name}", createDto.Name);

        try
        {
            var created = await _service.CreateAsync(createDto);
            _logger.LogInformation("Successfully created pet with ID: {Id}", created.Id);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create pet: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetDto>> Update(Guid id, [FromBody] UpdatePetDto updateDto)
    {
        _logger.LogInformation("Updating pet with ID: {Id}", id);

        try
        {
            var updated = await _service.UpdateAsync(id, updateDto);
            _logger.LogInformation("Successfully updated pet with ID: {Id}", id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Pet with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to update pet: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting pet with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            _logger.LogInformation("Successfully deleted pet with ID: {Id}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Pet with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
