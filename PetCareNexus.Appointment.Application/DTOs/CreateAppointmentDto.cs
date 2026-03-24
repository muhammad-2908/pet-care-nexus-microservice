// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new appointment
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new appointment.
/// This contains only the fields that the client needs to provide when scheduling a new appointment.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreateAppointmentDto
{
    /// <summary>
    /// Reference to the pet being seen (required)
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Reference to the pet's owner (required)
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Reference to the veterinarian conducting the appointment (required)
    /// </summary>
    public Guid VeterinarianId { get; set; }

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
    /// The type of appointment (optional, defaults to Checkup)
    /// </summary>
    public string AppointmentType { get; set; } = "Checkup";

    /// <summary>
    /// The reason for the appointment or chief complaint (optional)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Additional notes about the appointment (optional)
    /// </summary>
    public string? Notes { get; set; }
}
