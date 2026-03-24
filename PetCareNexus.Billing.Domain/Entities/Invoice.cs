// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Invoice entity representing billing invoices
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Billing.Domain.Entities;

/// <summary>
/// Represents an invoice for veterinary services.
/// Invoices itemize services provided and calculate the total amount due.
/// They track payment status and link to appointments and pet owners.
/// </summary>
public class Invoice : BaseEntity
{
    /// <summary>
    /// Reference to the pet owner who owes this invoice.
    /// Links to a PetOwner in the PetOwner Service.
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Reference to the appointment that generated this invoice.
    /// Links to an Appointment in the Appointment Service.
    /// Null for invoices not related to specific appointments (like product sales).
    /// </summary>
    public Guid? AppointmentId { get; set; }

    /// <summary>
    /// The unique invoice number shown to customers.
    /// Example: "INV-2025-001234"
    /// This is different from the internal database ID and is more user-friendly.
    /// </summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>
    /// When the invoice was created.
    /// </summary>
    public DateTime InvoiceDate { get; set; }

    /// <summary>
    /// When payment is due.
    /// Typically 30 days from invoice date, but can vary.
    /// Example: InvoiceDate + 30 days
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Total amount before tax.
    /// Sum of all line item totals.
    /// </summary>
    public decimal SubTotal { get; set; }

    /// <summary>
    /// Amount of sales tax applied.
    /// Calculated based on local tax rates and subtotal.
    /// Example: SubTotal * 0.0825 (for 8.25% tax rate)
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// Final total amount due.
    /// SubTotal + TaxAmount
    /// This is what the owner needs to pay.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// How much has been paid so far.
    /// Can be less than TotalAmount (partial payment) or equal (fully paid).
    /// </summary>
    public decimal AmountPaid { get; set; }

    /// <summary>
    /// Outstanding balance remaining.
    /// Calculated as: TotalAmount - AmountPaid
    /// </summary>
    public decimal Balance => TotalAmount - AmountPaid;

    /// <summary>
    /// The current status of the invoice.
    /// Example: Draft (not sent), Sent (sent to owner), Paid (fully paid),
    ///          Overdue (past due date), Cancelled (voided)
    /// </summary>
    public string Status { get; set; } = "Draft";

    /// <summary>
    /// Optional notes about this invoice.
    /// Could include payment terms, special instructions, etc.
    /// Example: "Net 30 days", "Please reference invoice number when paying"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Collection of individual line items on this invoice.
    /// Each line represents a service, product, or charge.
    /// </summary>
    public virtual ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();

    /// <summary>
    /// Collection of payments made against this invoice.
    /// An invoice can have multiple payments (partial payments, installments).
    /// </summary>
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
