// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new veterinarian schedule
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new veterinarian schedule.
/// This contains only the fields that the client needs to provide when creating a schedule.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreateVeterinarianScheduleDto
{
    /// <summary>
    /// Reference to the veterinarian (required)
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// Day of the week for this schedule (0 = Sunday, 6 = Saturday) (required)
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// When the veterinarian's shift starts on this day (required)
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the veterinarian's shift ends on this day (required)
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Optional notes about this schedule slot
    /// </summary>
    public string? Notes { get; set; }
}
