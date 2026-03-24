// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Payment entity representing payment transactions
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Billing.Domain.Entities;

/// <summary>
/// Represents a payment made toward an invoice.
/// Payments track when and how money was received from pet owners.
/// An invoice can have multiple payments (partial payments or installments).
/// </summary>
public class Payment : BaseEntity
{
    /// <summary>
    /// Reference to the invoice this payment is for.
    /// Links this payment to a specific invoice.
    /// </summary>
    public Guid InvoiceId { get; set; }

    /// <summary>
    /// When the payment was received.
    /// </summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// How much was paid in this transaction.
    /// Can be partial payment (less than balance) or full payment.
    /// Example: $50.00 partial payment on a $200 invoice
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// How the payment was made.
    /// Example: Cash, Card (credit/debit), Check, Online, BankTransfer
    /// Different payment methods may have different processing rules.
    /// </summary>
    public string PaymentMethod { get; set; } = "Cash";

    /// <summary>
    /// Reference number or transaction ID from payment processor.
    /// For cards: last 4 digits and authorization code
    /// For checks: check number
    /// For online: transaction ID
    /// Example: "Card ****1234 Auth:ABC123", "Check #4567"
    /// </summary>
    public string? TransactionReference { get; set; }

    /// <summary>
    /// Additional notes about this payment.
    /// Could include special circumstances, who received payment, etc.
    /// Example: "Received by Sarah at front desk", "Partial payment - owner will pay balance next week"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Receipt number issued for this payment.
    /// Example: "RCT-2025-001234"
    /// Owners can use this to reference their payment.
    /// </summary>
    public string? ReceiptNumber { get; set; }

    /// <summary>
    /// Whether the payment was successfully processed.
    /// For cash: always true
    /// For cards: false if declined
    /// For checks: false if bounced
    /// </summary>
    public bool IsSuccessful { get; set; } = true;

    /// <summary>
    /// Navigation property back to the invoice.
    /// Allows Entity Framework to load the parent invoice when needed.
    /// </summary>
    public virtual Invoice? Invoice { get; set; }
}
