// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing prescription
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing prescription.
/// This contains fields that can be updated after a prescription is created.
/// The examination reference and medication name should not be changed.
/// </summary>
public class UpdatePrescriptionDto
{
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
    /// Current status of the prescription (required)
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// When the prescription expires (optional)
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Number of refills allowed (optional)
    /// </summary>
    public int? RefillsAllowed { get; set; }
}
