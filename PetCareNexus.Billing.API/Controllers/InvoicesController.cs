// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for invoice operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Billing.Application.DTOs;
using PetCareNexus.Billing.Application.Services;

namespace PetCareNexus.Billing.API.Controllers;

/// <summary>
/// API Controller for managing invoices.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(IInvoiceService service, ILogger<InvoicesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetAll()
    {
        _logger.LogInformation("Retrieving all invoices");
        var invoices = await _service.GetAllAsync();
        return Ok(invoices);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving invoice with ID: {Id}", id);
        var invoice = await _service.GetByIdAsync(id);
        
        if (invoice == null)
        {
            _logger.LogWarning("Invoice with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(invoice);
    }

    [HttpGet("number/{invoiceNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceDto>> GetByInvoiceNumber(string invoiceNumber)
    {
        _logger.LogInformation("Retrieving invoice with number: {InvoiceNumber}", invoiceNumber);
        var invoice = await _service.GetByInvoiceNumberAsync(invoiceNumber);
        
        if (invoice == null)
        {
            _logger.LogWarning("Invoice with number {InvoiceNumber} not found", invoiceNumber);
            return NotFound();
        }

        return Ok(invoice);
    }

    [HttpGet("owner/{ownerId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetByOwnerId(Guid ownerId)
    {
        _logger.LogInformation("Retrieving invoices for owner ID: {OwnerId}", ownerId);
        var invoices = await _service.GetByOwnerIdAsync(ownerId);
        return Ok(invoices);
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetByStatus(string status)
    {
        _logger.LogInformation("Retrieving invoices with status: {Status}", status);
        var invoices = await _service.GetByStatusAsync(status);
        return Ok(invoices);
    }

    [HttpGet("overdue")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetOverdue()
    {
        _logger.LogInformation("Retrieving overdue invoices");
        var invoices = await _service.GetOverdueInvoicesAsync();
        return Ok(invoices);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InvoiceDto>> Create(CreateInvoiceDto createDto)
    {
        _logger.LogInformation("Creating new invoice for owner ID: {OwnerId}", createDto.OwnerId);
        
        try
        {
            var invoice = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating invoice");
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InvoiceDto>> Update(Guid id, UpdateInvoiceDto updateDto)
    {
        _logger.LogInformation("Updating invoice with ID: {Id}", id);
        
        try
        {
            var invoice = await _service.UpdateAsync(id, updateDto);
            return Ok(invoice);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Invoice with ID {Id} not found", id);
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating invoice {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting invoice with ID: {Id}", id);
        
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Invoice with ID {Id} not found", id);
            return NotFound();
        }
    }

    [HttpPost("{id}/recalculate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceDto>> Recalculate(Guid id)
    {
        _logger.LogInformation("Recalculating totals for invoice with ID: {Id}", id);
        
        try
        {
            var invoice = await _service.RecalculateTotalsAsync(id);
            return Ok(invoice);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Invoice with ID {Id} not found", id);
            return NotFound();
        }
    }
}
