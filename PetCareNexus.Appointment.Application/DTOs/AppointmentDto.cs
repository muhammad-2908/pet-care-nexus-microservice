// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Appointment entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for returning appointment information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about an appointment.
/// </summary>
public class AppointmentDto
{
    /// <summary>
    /// Unique identifier for the appointment
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the pet being seen
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the pet's owner
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Reference to the veterinarian conducting the appointment
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// The date of the appointment
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// When the appointment begins
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the appointment ends
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// The full date and time when the appointment starts
    /// </summary>
    public DateTime StartDateTime { get; set; }

    /// <summary>
    /// The full date and time when the appointment ends
    /// </summary>
    public DateTime EndDateTime { get; set; }

    /// <summary>
    /// The type of appointment
    /// </summary>
    public string AppointmentType { get; set; } = "Checkup";

    /// <summary>
    /// The current status of the appointment
    /// </summary>
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// The reason for the appointment or chief complaint
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Additional notes about the appointment
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When the appointment was confirmed by the owner
    /// </summary>
    public DateTime? ConfirmedDate { get; set; }

    /// <summary>
    /// When the appointment was cancelled
    /// </summary>
    public DateTime? CancelledDate { get; set; }

    /// <summary>
    /// Reason for cancellation if applicable
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// When this appointment record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this appointment record was last updated
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
