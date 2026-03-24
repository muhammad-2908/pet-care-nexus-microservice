// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Supply entity representing medical supplies inventory
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Inventory.Domain.Entities;

/// <summary>
/// Represents medical supplies (non-medication items) in the clinic.
/// This includes bandages, syringes, diagnostic supplies, surgical supplies, etc.
/// Tracks quantities and helps ensure we have what we need for daily operations.
/// </summary>
public class Supply : BaseEntity
{
    /// <summary>
    /// The name of the supply item.
    /// Example: "3ml Syringe", "Sterile Gauze 4x4", "Examination Gloves (Large)"
    /// </summary>
    public string SupplyName { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the supply.
    /// Example: "Disposable 3ml luer lock syringe with 22g needle"
    /// Helps staff identify the correct item.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Category of supply for organization.
    /// Example: "Syringes & Needles", "Bandages & Wraps", "Diagnostic Supplies",
    ///          "Surgical Instruments", "Cleaning Supplies", "Office Supplies"
    /// Makes it easier to find and manage supplies.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// How many units currently in stock.
    /// Example: 500 (syringes), 25 (boxes of gauze)
    /// This number changes as supplies are used and restocked.
    /// </summary>
    public int QuantityInStock { get; set; }

    /// <summary>
    /// The unit of measurement for this supply.
    /// Example: "Each", "Box", "Case", "Roll", "Pair"
    /// Clarifies what the quantity number represents.
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// The inventory level that triggers a reorder.
    /// Example: If set to 100, alert when stock drops to 100 units
    /// Prevents running out of essential supplies.
    /// </summary>
    public int? ReorderLevel { get; set; }

    /// <summary>
    /// Whether stock level is at or below reorder level.
    /// Calculated property to identify supplies that need reordering.
    /// </summary>
    public bool IsLowStock => ReorderLevel.HasValue && QuantityInStock <= ReorderLevel.Value;

    /// <summary>
    /// Cost per unit for this supply.
    /// Example: $0.25 per syringe, $15.00 per box of gauze
    /// Used for budgeting and inventory valuation.
    /// </summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>
    /// Name of the supplier or vendor.
    /// Example: "Henry Schein Animal Health", "Patterson Veterinary"
    /// Used for reordering supplies.
    /// </summary>
    public string? Supplier { get; set; }

    /// <summary>
    /// Supplier's product code or SKU.
    /// Example: "SKU-123456"
    /// Makes reordering easier and ensures we get the exact item.
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// Whether this item can be billed to clients.
    /// Some supplies are included in service fees, others are billed separately.
    /// Example: true for bandages sent home with pet, false for office paper
    /// </summary>
    public bool IsBillable { get; set; } = false;

    /// <summary>
    /// Price to charge clients if this item is billable.
    /// Typically higher than UnitPrice to include markup.
    /// Example: Buy for $0.25, sell for $1.00
    /// </summary>
    public decimal? ChargePrice { get; set; }

    /// <summary>
    /// Location where this supply is stored.
    /// Example: "Cabinet A - Shelf 2", "Exam Room 3", "Storage Closet"
    /// Helps staff find items quickly.
    /// </summary>
    public string? StorageLocation { get; set; }

    /// <summary>
    /// Whether this supply is currently available for use.
    /// Inactive items might be discontinued or temporarily unavailable.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
