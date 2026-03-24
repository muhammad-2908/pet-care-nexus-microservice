// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new examination
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new examination.
/// This contains only the fields that the client needs to provide when recording a new examination.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreateExaminationDto
{
    /// <summary>
    /// Reference to the appointment (optional)
    /// </summary>
    public Guid? AppointmentId { get; set; }

    /// <summary>
    /// Reference to the pet being examined (required)
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the veterinarian performing the examination (required)
    /// </summary>
    public Guid VeterinarianId { get; set; }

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
