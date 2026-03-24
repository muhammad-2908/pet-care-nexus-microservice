// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: API Controller for payment operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Billing.Application.DTOs;
using PetCareNexus.Billing.Application.Services;

namespace PetCareNexus.Billing.API.Controllers;

/// <summary>
/// API Controller for managing payments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService service, ILogger<PaymentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentDto>> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving payment with ID: {Id}", id);
        var payment = await _service.GetByIdAsync(id);
        
        if (payment == null)
        {
            _logger.LogWarning("Payment with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(payment);
    }

    [HttpGet("invoice/{invoiceId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetByInvoiceId(Guid invoiceId)
    {
        _logger.LogInformation("Retrieving payments for invoice ID: {InvoiceId}", invoiceId);
        var payments = await _service.GetByInvoiceIdAsync(invoiceId);
        return Ok(payments);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaymentDto>> Create(CreatePaymentDto createDto)
    {
        _logger.LogInformation("Recording new payment for invoice ID: {InvoiceId}", createDto.InvoiceId);
        
        try
        {
            var payment = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Invoice not found for payment");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid payment amount");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating payment");
            return BadRequest(ex.Message);
        }
    }
}
