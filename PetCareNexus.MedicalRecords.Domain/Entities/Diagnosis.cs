// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Diagnosis entity representing medical diagnoses
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.MedicalRecords.Domain.Entities;

/// <summary>
/// Represents a medical diagnosis for a pet.
/// A diagnosis is the veterinarian's determination of what condition the pet has.
/// Multiple diagnoses can be made during a single examination.
/// </summary>
public class Diagnosis : BaseEntity
{
    /// <summary>
    /// Reference to the examination where this diagnosis was made.
    /// Links back to the Examination record.
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Optional medical code for the diagnosis.
    /// Could be ICD code or veterinary-specific diagnostic code.
    /// Example: "K00.0" for dental caries
    /// </summary>
    public string? DiagnosisCode { get; set; }

    /// <summary>
    /// Human-readable description of the diagnosis.
    /// Example: "Acute otitis externa (ear infection)", "Dental disease with calculus"
    /// This is what gets communicated to the pet owner.
    /// </summary>
    public string DiagnosisDescription { get; set; } = string.Empty;

    /// <summary>
    /// How severe the condition is.
    /// Example: Mild, Moderate, Severe, Critical
    /// Severity helps prioritize treatment and inform prognosis.
    /// </summary>
    public string? Severity { get; set; }

    /// <summary>
    /// Additional notes about the diagnosis.
    /// Could include context, differential diagnoses considered, etc.
    /// Example: "Rule out foreign body; monitor for 48 hours"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property back to the examination.
    /// Allows Entity Framework to load the examination when needed.
    /// </summary>
    public virtual Examination? Examination { get; set; }
}
