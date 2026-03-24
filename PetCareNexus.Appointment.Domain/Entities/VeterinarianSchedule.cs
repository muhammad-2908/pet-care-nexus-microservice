// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Veterinarian schedule entity for availability management
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Appointment.Domain.Entities;

/// <summary>
/// Represents a veterinarian's regular weekly schedule.
/// This defines when each vet is available to see patients.
/// Used to show available time slots when booking appointments.
/// </summary>
public class VeterinarianSchedule : BaseEntity
{
    /// <summary>
    /// Reference to the veterinarian.
    /// Links to a User (with Veterinarian role) in the Identity Service.
    /// </summary>
    public Guid VeterinarianId { get; set; }

    /// <summary>
    /// Day of the week for this schedule.
    /// 0 = Sunday, 1 = Monday, 2 = Tuesday, etc.
    /// Example: 1 for Monday
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// When the veterinarian's shift starts on this day.
    /// Example: 09:00 AM
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// When the veterinarian's shift ends on this day.
    /// Example: 05:00 PM
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Whether the veterinarian is available on this day and time.
    /// False means the vet is off or unavailable (vacation, conference, etc.)
    /// This allows temporary blocking of time slots without deleting the schedule.
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Optional notes about this schedule slot.
    /// Example: "Surgery days only", "Emergency room shift"
    /// </summary>
    public string? Notes { get; set; }
}
