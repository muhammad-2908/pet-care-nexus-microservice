// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Prescription entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for returning prescription information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a prescription.
/// </summary>
public class PrescriptionDto
{
    /// <summary>
    /// Unique identifier for the prescription
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the examination
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Name of the medication
    /// </summary>
    public string MedicationName { get; set; } = string.Empty;

    /// <summary>
    /// Dosage per administration
    /// </summary>
    public string Dosage { get; set; } = string.Empty;

    /// <summary>
    /// How often to administer
    /// </summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>
    /// How long to continue medication
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Detailed administration instructions (optional)
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// Current status of the prescription
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// When the prescription was written
    /// </summary>
    public DateTime PrescribedDate { get; set; }

    /// <summary>
    /// When the prescription expires (optional)
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Number of refills allowed (optional)
    /// </summary>
    public int? RefillsAllowed { get; set; }

    /// <summary>
    /// When this prescription record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this prescription record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
