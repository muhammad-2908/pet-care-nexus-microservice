// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new Invoice
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Billing.Application.DTOs;

/// <summary>
/// Data Transfer Object for creating a new Invoice.
/// Contains only the fields needed to create an invoice.
/// </summary>
public class CreateInvoiceDto
{
    public Guid OwnerId { get; set; }
    public Guid? AppointmentId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal TaxRate { get; set; } = 0.0825m;
    public string? Notes { get; set; }
    public List<CreateInvoiceLineItemDto> LineItems { get; set; } = new();
}
