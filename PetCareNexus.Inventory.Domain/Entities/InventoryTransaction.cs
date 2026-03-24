// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Inventory transaction entity for tracking stock movements
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Inventory.Domain.Entities;

/// <summary>
/// Represents a transaction that changes inventory levels.
/// Every time we add or remove stock, we create a transaction record.
/// This provides a complete audit trail of all inventory movements.
/// </summary>
public class InventoryTransaction : BaseEntity
{
    /// <summary>
    /// Reference to the item (medication or supply) affected by this transaction.
    /// This could be either a Medication ID or Supply ID.
    /// We store it generically since this table tracks both types.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// What type of item this is.
    /// Example: "Medication", "Supply"
    /// Tells us which table ItemId refers to.
    /// </summary>
    public string ItemType { get; set; } = string.Empty;

    /// <summary>
    /// The type of transaction.
    /// Example: "Purchase" (adding stock from supplier),
    ///          "Usage" (used in clinic),
    ///          "Sale" (sold to client),
    ///          "Adjustment" (inventory count correction),
    ///          "Expired" (removed due to expiration),
    ///          "Return" (returned to supplier),
    ///          "Transfer" (moved to different location)
    /// </summary>
    public string TransactionType { get; set; } = string.Empty;

    /// <summary>
    /// How many units were added or removed.
    /// Positive for additions, negative for removals.
    /// Example: +100 for purchase, -5 for usage
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// The stock level after this transaction.
    /// Helps verify calculations and troubleshoot discrepancies.
    /// Example: If we had 50 and added 100, QuantityAfter = 150
    /// </summary>
    public int QuantityAfter { get; set; }

    /// <summary>
    /// When this transaction occurred.
    /// </summary>
    public DateTime TransactionDate { get; set; }

    /// <summary>
    /// Reference number for this transaction.
    /// Could be purchase order number, invoice number, etc.
    /// Example: "PO-2025-1234", "INV-001234"
    /// </summary>
    public string? Reference { get; set; }

    /// <summary>
    /// Reference to the user who performed this transaction.
    /// Links to a User in the Identity Service.
    /// Important for accountability and audit trail.
    /// </summary>
    public Guid? PerformedBy { get; set; }

    /// <summary>
    /// Cost per unit for this transaction.
    /// Useful for purchases to track changing costs over time.
    /// Example: $2.50 per unit
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// Total cost for this transaction.
    /// Calculated as: Quantity * UnitCost
    /// Example: 100 units * $2.50 = $250.00
    /// </summary>
    public decimal? TotalCost { get; set; }

    /// <summary>
    /// Additional notes about this transaction.
    /// Example: "Received shipment from Pfizer",
    ///          "Used during emergency surgery for patient Max",
    ///          "Expired batch disposed of properly"
    /// Provides context for the transaction.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Reason for the transaction if it's an adjustment.
    /// Example: "Physical count revealed discrepancy",
    ///          "Damaged in storage",
    ///          "Stolen"
    /// Helps explain unexpected changes.
    /// </summary>
    public string? Reason { get; set; }
}
