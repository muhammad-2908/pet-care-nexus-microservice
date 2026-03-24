// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for role operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Identity.Application.DTOs;
using PetCareNexus.Identity.Application.Services;

namespace PetCareNexus.Identity.API.Controllers;

/// <summary>
/// API Controller for managing roles.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;
    private readonly ILogger<RolesController> _logger;

    public RolesController(IRoleService service, ILogger<RolesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll([FromQuery] bool activeOnly = false)
    {
        _logger.LogInformation("Retrieving all roles");
        var roles = await _service.GetAllAsync(activeOnly);
        return Ok(roles);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving role with ID: {Id}", id);
        var role = await _service.GetByIdAsync(id);

        if (role == null)
        {
            _logger.LogWarning("Role with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(role);
    }

    [HttpGet("name/{roleName}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleDto>> GetByName(string roleName)
    {
        _logger.LogInformation("Retrieving role with name: {RoleName}", roleName);
        var role = await _service.GetByNameAsync(roleName);

        if (role == null)
        {
            _logger.LogWarning("Role with name {RoleName} not found", roleName);
            return NotFound();
        }

        return Ok(role);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RoleDto>> Create([FromBody] CreateRoleDto createDto)
    {
        _logger.LogInformation("Creating new role: {RoleName}", createDto.RoleName);

        try
        {
            var role = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = role.Id }, role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleDto>> Update(Guid id, [FromBody] UpdateRoleDto updateDto)
    {
        _logger.LogInformation("Updating role with ID: {Id}", id);

        try
        {
            var role = await _service.UpdateAsync(id, updateDto);
            return Ok(role);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Role with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting role with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Role with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
