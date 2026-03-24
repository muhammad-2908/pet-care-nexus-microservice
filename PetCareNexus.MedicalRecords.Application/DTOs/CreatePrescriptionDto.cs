// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new prescription
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new prescription.
/// This contains only the fields that the client needs to provide when creating a prescription.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreatePrescriptionDto
{
    /// <summary>
    /// Reference to the examination (required)
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Name of the medication (required)
    /// </summary>
    public string MedicationName { get; set; } = string.Empty;

    /// <summary>
    /// Dosage per administration (required)
    /// </summary>
    public string Dosage { get; set; } = string.Empty;

    /// <summary>
    /// How often to administer (required)
    /// </summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>
    /// How long to continue medication (required)
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Detailed administration instructions (optional)
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// When the prescription was written (required)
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
}
