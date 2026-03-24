// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for user operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Identity.Application.DTOs;
using PetCareNexus.Identity.Application.Services;

namespace PetCareNexus.Identity.API.Controllers;

/// <summary>
/// API Controller for managing users.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService service, ILogger<UsersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll([FromQuery] bool activeOnly = false)
    {
        _logger.LogInformation("Retrieving all users");
        var users = await _service.GetAllAsync(activeOnly);
        return Ok(users);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving user with ID: {Id}", id);
        var user = await _service.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning("User with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(user);
    }

    [HttpGet("email/{email}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetByEmail(string email)
    {
        _logger.LogInformation("Retrieving user with email: {Email}", email);
        var user = await _service.GetByEmailAsync(email);

        if (user == null)
        {
            _logger.LogWarning("User with email {Email} not found", email);
            return NotFound();
        }

        return Ok(user);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto createDto)
    {
        _logger.LogInformation("Creating new user with email: {Email}", createDto.Email);

        try
        {
            var user = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserDto updateDto)
    {
        _logger.LogInformation("Updating user with ID: {Id}", id);

        try
        {
            var user = await _service.UpdateAsync(id, updateDto);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("User with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting user with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("User with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{userId}/roles/{roleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> AssignRole(Guid userId, Guid roleId)
    {
        _logger.LogInformation("Assigning role {RoleId} to user {UserId}", roleId, userId);

        try
        {
            var user = await _service.AssignRoleAsync(userId, roleId);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{userId}/roles/{roleId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveRole(Guid userId, Guid roleId)
    {
        _logger.LogInformation("Removing role {RoleId} from user {UserId}", roleId, userId);
        await _service.RemoveRoleAsync(userId, roleId);
        return NoContent();
    }
}
