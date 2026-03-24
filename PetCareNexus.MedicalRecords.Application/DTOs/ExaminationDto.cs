// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Examination entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for returning examination information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about an examination.
/// </summary>
public class ExaminationDto
{
    /// <summary>
    /// Unique identifier for the examination
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the appointment (optional)
    /// </summary>
    public Guid? AppointmentId { get; set; }

    /// <summary>
    /// Reference to the pet being examined
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the veterinarian performing the examination
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// When the examination took place
    /// </summary>
    public DateTime ExaminationDate { get; set; }

    /// <summary>
    /// The main reason for the visit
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

    /// <summary>
    /// Collection of diagnoses made during this examination
    /// </summary>
    public List<DiagnosisDto> Diagnoses { get; set; } = new();

    /// <summary>
    /// Collection of prescriptions written during this examination
    /// </summary>
    public List<PrescriptionDto> Prescriptions { get; set; } = new();

    /// <summary>
    /// Collection of treatment plans created during this examination
    /// </summary>
    public List<TreatmentPlanDto> TreatmentPlans { get; set; } = new();

    /// <summary>
    /// When this examination record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this examination record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
