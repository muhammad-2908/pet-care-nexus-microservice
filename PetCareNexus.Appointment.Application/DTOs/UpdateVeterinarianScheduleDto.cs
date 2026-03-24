// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing veterinarian schedule
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing veterinarian schedule.
/// This contains fields that can be updated after a schedule is created.
/// </summary>
public class UpdateVeterinarianScheduleDto
{
    /// <summary>
    /// When the veterinarian's shift starts on this day (required)
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the veterinarian's shift ends on this day (required)
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Whether the veterinarian is available on this day and time (required)
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// Optional notes about this schedule slot
    /// </summary>
    public string? Notes { get; set; }
}
