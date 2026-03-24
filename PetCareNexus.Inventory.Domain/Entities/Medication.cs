// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Medication entity representing medication inventory
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Inventory.Domain.Entities;

/// <summary>
/// Represents medication inventory in the clinic.
/// Tracks what medications are in stock, quantities, pricing, and expiration dates.
/// Critical for ensuring we have needed medications and don't use expired ones.
/// </summary>
public class Medication : BaseEntity
{
    /// <summary>
    /// The name of the medication.
    /// Example: "Amoxicillin", "Carprofen", "Prednis one"
    /// This is the standard drug name, not brand names.
    /// </summary>
    public string MedicationName { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the medication.
    /// Example: "Broad spectrum antibiotic for bacterial infections"
    /// Helps staff understand what the medication is for.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Category or type of medication.
    /// Example: "Antibiotic", "Anti-inflammatory", "Pain reliever", "Antiparasitic"
    /// Used for organizing and searching inventory.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// The strength or concentration of the medication.
    /// Example: "500mg", "100mg/ml", "2.5%"
    /// Important for prescribing correct dosages.
    /// </summary>
    public string? Strength { get; set; }

    /// <summary>
    /// The form of the medication.
    /// Example: "Tablet", "Capsule", "Liquid", "Injectable", "Topical"
    /// Different forms have different uses and storage requirements.
    /// </summary>
    public string? Form { get; set; }

    /// <summary>
    /// Price per unit for this medication.
    /// Example: $2.50 per tablet, $45.00 per bottle
    /// Used for billing and inventory valuation.
    /// </summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>
    /// How many units currently in stock.
    /// Example: 250 (tablets), 10 (bottles)
    /// This number goes down when medications are dispensed and up when restocked.
    /// </summary>
    public int QuantityInStock { get; set; }

    /// <summary>
    /// The inventory level that triggers a reorder.
    /// Example: If set to 50, alert when stock drops to 50 units
    /// Prevents running out of critical medications.
    /// </summary>
    public int? ReorderLevel { get; set; }

    /// <summary>
    /// When this batch of medication expires.
    /// Expired medications cannot be used and must be disposed of properly.
    /// We track this to prevent dispensing expired drugs.
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Whether this medication is about to expire (within 90 days).
    /// Calculated property to help identify medications that need attention.
    /// </summary>
    public bool IsNearExpiry => ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.UtcNow.AddDays(90);

    /// <summary>
    /// Whether this medication has expired.
    /// Calculated property for safety checks.
    /// </summary>
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;

    /// <summary>
    /// Whether stock level is at or below reorder level.
    /// Calculated property to identify medications that need reordering.
    /// </summary>
    public bool IsLowStock => ReorderLevel.HasValue && QuantityInStock <= ReorderLevel.Value;

    /// <summary>
    /// Batch or lot number from manufacturer.
    /// Example: "LOT-12345"
    /// Important for recalls and quality tracking.
    /// </summary>
    public string? BatchNumber { get; set; }

    /// <summary>
    /// Name of the supplier or manufacturer.
    /// Example: "Pfizer Animal Health", "Zoetis"
    /// Used for reordering and quality issues.
    /// </summary>
    public string? Supplier { get; set; }

    /// <summary>
    /// National Drug Code or other product identifier.
    /// Example: "12345-678-90"
    /// Standard identification number for medications.
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// Whether this medication requires controlled substance tracking.
    /// Example: true for narcotics, false for regular medications
    /// Controlled substances have extra legal requirements.
    /// </summary>
    public bool IsControlledSubstance { get; set; } = false;

    /// <summary>
    /// Special storage requirements.
    /// Example: "Refrigerate 2-8°C", "Keep away from light", "Room temperature"
    /// Ensures proper medication storage.
    /// </summary>
    public string? StorageInstructions { get; set; }
}
