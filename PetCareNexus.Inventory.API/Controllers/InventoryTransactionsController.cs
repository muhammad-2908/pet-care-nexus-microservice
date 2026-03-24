// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for inventorytransaction operations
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
public class InventoryTransactionsController : ControllerBase
{
    private readonly IInventoryTransactionService _service;
    private readonly ILogger<InventoryTransactionsController> _logger;

    public InventoryTransactionsController(IInventoryTransactionService service, ILogger<InventoryTransactionsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InventoryTransactionDto>>> GetAll()
    {
        _logger.LogInformation("Retrieving all inventorytransactions");
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryTransactionDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving inventorytransaction with ID: {Id}", id);
        var entity = await _service.GetByIdAsync(id);

        if (entity == null)
        {
            _logger.LogWarning("InventoryTransaction with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(entity);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InventoryTransactionDto>> Create([FromBody] CreateInventoryTransactionDto createDto)
    {
        _logger.LogInformation("Creating new inventorytransaction");

        try
        {
            var entity = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating inventorytransaction");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryTransactionDto>> Update(Guid id, [FromBody] UpdateInventoryTransactionDto updateDto)
    {
        _logger.LogInformation("Updating inventorytransaction with ID: {Id}", id);

        try
        {
            var entity = await _service.UpdateAsync(id, updateDto);
            return Ok(entity);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("InventoryTransaction with ID {Id} not found for update", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting inventorytransaction with ID: {Id}", id);

        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("InventoryTransaction with ID {Id} not found for deletion", id);
            return NotFound(new { message = ex.Message });
        }
    }
}
