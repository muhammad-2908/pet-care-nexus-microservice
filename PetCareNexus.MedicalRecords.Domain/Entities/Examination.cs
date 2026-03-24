// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Examination entity representing medical examinations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.MedicalRecords.Domain.Entities;

/// <summary>
/// Represents a medical examination performed on a pet.
/// This is the core medical record that documents what happened during a vet visit.
/// Includes vital signs, observations, and clinical notes.
/// </summary>
public class Examination : BaseEntity
{
    /// <summary>
    /// Reference to the appointment that this examination is for.
    /// Links to an Appointment in the Appointment Service.
    /// Null if this was a walk-in or emergency visit without a scheduled appointment.
    /// </summary>
    public Guid? AppointmentId { get; set; }

    /// <summary>
    /// Reference to the pet being examined.
    /// Links to a Pet in the Pet Service.
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the veterinarian performing the examination.
    /// Links to a User (with Veterinarian role) in the Identity Service.
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// When the examination took place.
    /// </summary>
    public DateTime ExaminationDate { get; set; }

    /// <summary>
    /// The main reason for the visit or primary complaint.
    /// Example: "Vomiting for 2 days", "Annual wellness check", "Limping"
    /// This is what the owner reported as the problem.
    /// </summary>
    public string? ChiefComplaint { get; set; }

    /// <summary>
    /// The pet's body temperature in Fahrenheit.
    /// Normal for dogs: 101-102.5°F
    /// Normal for cats: 100.5-102.5°F
    /// Example: 101.5
    /// </summary>
    public decimal? Temperature { get; set; }

    /// <summary>
    /// The pet's weight in pounds at time of examination.
    /// Important for tracking weight changes and calculating medication doses.
    /// Example: 45.5
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// The pet's heart rate in beats per minute.
    /// Normal for dogs: 60-140 bpm (varies by size)
    /// Normal for cats: 140-220 bpm
    /// Example: 85
    /// </summary>
    public int? HeartRate { get; set; }

    /// <summary>
    /// The pet's respiratory rate (breaths per minute).
    /// Normal for dogs: 10-30 breaths/minute
    /// Normal for cats: 20-30 breaths/minute
    /// Example: 22
    /// </summary>
    public int? RespiratoryRate { get; set; }

    /// <summary>
    /// The veterinarian's detailed notes about the examination.
    /// Includes observations, physical exam findings, assessment, and plan.
    /// Example: "Physical exam revealed swollen left hind paw, no fractures palpated..."
    /// </summary>
    public string? ClinicalNotes { get; set; }

    /// <summary>
    /// Collection of diagnoses made during this examination.
    /// A single examination can result in multiple diagnoses.
    /// Example: Ear infection and dental disease
    /// </summary>
    public virtual ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

    /// <summary>
    /// Collection of prescriptions written during this examination.
    /// Multiple medications can be prescribed in one visit.
    /// </summary>
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    /// <summary>
    /// Collection of treatment plans created during this examination.
    /// Treatment plans outline ongoing care beyond just medications.
    /// </summary>
    public virtual ICollection<TreatmentPlan> TreatmentPlans { get; set; } = new List<TreatmentPlan>();
}
