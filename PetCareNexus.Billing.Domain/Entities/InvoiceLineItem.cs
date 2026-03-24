// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Invoice line item entity representing individual charges
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Billing.Domain.Entities;

/// <summary>
/// Represents a single line item on an invoice.
/// Each line item represents one service, product, or charge.
/// Multiple line items make up the complete invoice.
/// </summary>
public class InvoiceLineItem : BaseEntity
{
    /// <summary>
    /// Reference to the parent invoice.
    /// Links this line item back to its invoice.
    /// </summary>
    public Guid InvoiceId { get; set; }

    /// <summary>
    /// Description of what is being charged.
    /// Example: "Annual wellness exam", "Rabies vaccination", "Pain medication (3 days)"
    /// This is what appears on the invoice shown to the owner.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// How many units of this item.
    /// Example: 1 for a single exam, 3 for a 3-day medication supply
    /// Default is 1 for services that don't have quantities.
    /// </summary>
    public decimal Quantity { get; set; } = 1;

    /// <summary>
    /// Price per unit.
    /// Example: $75.00 for an exam, $25.00 per day of medication
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Total price for this line item.
    /// Calculated as: Quantity * UnitPrice
    /// Example: 3 * $25.00 = $75.00
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Whether tax applies to this line item.
    /// Some items may be tax-exempt (like certain medications).
    /// Default is true (taxable).
    /// </summary>
    public bool IsTaxable { get; set; } = true;

    /// <summary>
    /// Optional reference to a service code or product code.
    /// Example: "SVC-001" for wellness exam, "PROD-VAX-RAB" for rabies vaccine
    /// Used for tracking and reporting purposes.
    /// </summary>
    public string? ItemCode { get; set; }

    /// <summary>
    /// Navigation property back to the invoice.
    /// Allows Entity Framework to load the parent invoice when needed.
    /// </summary>
    public virtual Invoice? Invoice { get; set; }
}
