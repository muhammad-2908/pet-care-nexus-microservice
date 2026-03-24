// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Prescription entity representing medication prescriptions
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.MedicalRecords.Domain.Entities;

/// <summary>
/// Represents a medication prescription for a pet.
/// Prescriptions tell the owner what medication to give, how much, and how often.
/// They're created during examinations and tracked until completed.
/// </summary>
public class Prescription : BaseEntity
{
    /// <summary>
    /// Reference to the examination where this prescription was written.
    /// Links back to the Examination record.
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// The name of the medication being prescribed.
    /// Example: "Amoxicillin", "Prednisone", "Carprofen"
    /// </summary>
    public string MedicationName { get; set; } = string.Empty;

    /// <summary>
    /// How much medication to give per dose.
    /// Example: "50mg", "1 tablet", "5ml"
    /// </summary>
    public string Dosage { get; set; } = string.Empty;

    /// <summary>
    /// How often to give the medication.
    /// Example: "Twice daily", "Every 8 hours", "Once daily with food"
    /// </summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>
    /// How long to continue the medication.
    /// Example: "7 days", "14 days", "Until gone"
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Detailed instructions for administering the medication.
    /// Example: "Give with food to reduce stomach upset", "Complete full course even if symptoms improve"
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// The current status of the prescription.
    /// Example: Active (being taken), Completed (finished), Discontinued (stopped early)
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// When the prescription was written.
    /// </summary>
    public DateTime PrescribedDate { get; set; }

    /// <summary>
    /// When the prescription should end (calculated from PrescribedDate + Duration).
    /// Optional because some prescriptions are ongoing.
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Number of refills allowed.
    /// Example: 0 (no refills), 1, 2, etc.
    /// Some medications require a new exam for refills.
    /// </summary>
    public int? RefillsAllowed { get; set; }

    /// <summary>
    /// Navigation property back to the examination.
    /// Allows Entity Framework to load the examination when needed.
    /// </summary>
    public virtual Examination? Examination { get; set; }
}
