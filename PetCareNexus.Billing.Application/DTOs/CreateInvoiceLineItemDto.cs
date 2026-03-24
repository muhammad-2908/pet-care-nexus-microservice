// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new InvoiceLineItem
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Billing.Application.DTOs;

/// <summary>
/// Data Transfer Object for creating a new InvoiceLineItem.
/// </summary>
public class CreateInvoiceLineItemDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public bool IsTaxable { get; set; } = true;
    public string? ItemCode { get; set; }
}
