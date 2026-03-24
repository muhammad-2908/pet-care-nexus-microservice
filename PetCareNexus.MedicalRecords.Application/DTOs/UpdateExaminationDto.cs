// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing examination
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing examination.
/// This contains fields that can be updated after an examination is created.
/// Core fields like PetId and VeterinarianId cannot be changed.
/// </summary>
public class UpdateExaminationDto
{
    /// <summary>
    /// When the examination took place (required)
    /// </summary>
    public DateTime ExaminationDate { get; set; }

    /// <summary>
    /// The main reason for the visit (optional)
    /// </summary>
    public string? ChiefComplaint { get; set; }

    /// <summary>
    /// Pet's body temperature in Fahrenheit (optional)
    /// </summary>
    public decimal? Temperature { get; set; }

    /// <summary>
    /// Pet's weight in pounds (optional)
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// Pet's heart rate in beats per minute (optional)
    /// </summary>
    public int? HeartRate { get; set; }

    /// <summary>
    /// Pet's respiratory rate (breaths per minute) (optional)
    /// </summary>
    public int? RespiratoryRate { get; set; }

    /// <summary>
    /// Veterinarian's detailed notes (optional)
    /// </summary>
    public string? ClinicalNotes { get; set; }
}
