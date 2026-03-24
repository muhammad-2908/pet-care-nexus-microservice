// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Appointment entity representing scheduled veterinary visits
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Appointment.Domain.Entities;

/// <summary>
/// Represents a scheduled appointment at the veterinary clinic.
/// Appointments connect a pet, owner, and veterinarian at a specific date and time.
/// They are the core of the clinic's scheduling system.
/// </summary>
public class Appointment : BaseEntity
{
    /// <summary>
    /// Reference to the pet being seen.
    /// Links to a Pet in the Pet Service.
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the pet's owner.
    /// Links to a PetOwner in the PetOwner Service.
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Reference to the veterinarian conducting the appointment.
    /// Links to a User (with Veterinarian role) in the Identity Service.
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// The date of the appointment.
    /// Example: 2025-12-25
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// When the appointment begins.
    /// Example: 10:00 AM
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the appointment ends.
    /// Example: 10:30 AM (for a 30-minute appointment)
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// The full date and time when the appointment starts.
    /// Combines AppointmentDate and StartTime for easier querying.
    /// </summary>
    public DateTime StartDateTime => AppointmentDate.Date.Add(StartTime);

    /// <summary>
    /// The full date and time when the appointment ends.
    /// Combines AppointmentDate and EndTime for easier querying.
    /// </summary>
    public DateTime EndDateTime => AppointmentDate.Date.Add(EndTime);

    /// <summary>
    /// The type of appointment.
    /// Example: Checkup, Surgery, Emergency, Vaccination, FollowUp, Other
    /// Different types may have different durations and requirements.
    /// </summary>
    public string AppointmentType { get; set; } = "Checkup";

    /// <summary>
    /// The current status of the appointment.
    /// Example: Scheduled, Confirmed, InProgress, Completed, Cancelled, NoShow
    /// Status tracking helps manage the clinic workflow.
    /// </summary>
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// The reason for the appointment or chief complaint.
    /// Example: "Annual checkup", "Limping on left paw", "Vomiting"
    /// This helps the vet prepare for the visit.
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Additional notes about the appointment.
    /// Could include special instructions, preparation requirements, etc.
    /// Example: "Bring previous X-rays", "Fasting required"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When the appointment was confirmed by the owner.
    /// Null if not yet confirmed.
    /// Many clinics call to confirm appointments 24 hours in advance.
    /// </summary>
    public DateTime? ConfirmedDate { get; set; }

    /// <summary>
    /// When the appointment was cancelled.
    /// Null if not cancelled.
    /// We track cancellations for reporting and no-show patterns.
    /// </summary>
    public DateTime? CancelledDate { get; set; }

    /// <summary>
    /// Reason for cancellation if applicable.
    /// Example: "Owner conflict", "Pet feeling better", "Emergency elsewhere"
    /// </summary>
    public string? CancellationReason { get; set; }
}
