// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing appointment
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing appointment.
/// This contains fields that can be updated after an appointment is created.
/// </summary>
public class UpdateAppointmentDto
{
    /// <summary>
    /// The date of the appointment (required)
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// When the appointment begins (required)
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the appointment ends (required)
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// The type of appointment (required)
    /// </summary>
    public string AppointmentType { get; set; } = "Checkup";

    /// <summary>
    /// The current status of the appointment (required)
    /// </summary>
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// The reason for the appointment or chief complaint (optional)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Additional notes about the appointment (optional)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When the appointment was confirmed by the owner (optional)
    /// </summary>
    public DateTime? ConfirmedDate { get; set; }

    /// <summary>
    /// When the appointment was cancelled (optional)
    /// </summary>
    public DateTime? CancelledDate { get; set; }

    /// <summary>
    /// Reason for cancellation if applicable (optional)
    /// </summary>
    public string? CancellationReason { get; set; }
}
