// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for VeterinarianSchedule entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for returning veterinarian schedule information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a veterinarian's schedule.
/// </summary>
public class VeterinarianScheduleDto
{
    /// <summary>
    /// Unique identifier for the schedule
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the veterinarian
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// Day of the week for this schedule (0 = Sunday, 6 = Saturday)
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// When the veterinarian's shift starts on this day
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the veterinarian's shift ends on this day
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Whether the veterinarian is available on this day and time
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// Optional notes about this schedule slot
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When this schedule record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this schedule record was last updated
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
