// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for veterinarian schedule business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Services;

/// <summary>
/// Interface defining business logic operations for veterinarian schedules.
/// This is the contract that defines what operations we can perform on schedule data.
/// Think of it as the "menu" of business operations available for veterinarian schedules.
/// </summary>
public interface IVeterinarianScheduleService
{
    /// <summary>
    /// Gets a single veterinarian schedule by its unique ID.
    /// Returns null if the schedule doesn't exist.
    /// </summary>
    /// <param name="id">The unique identifier of the schedule</param>
    /// <returns>Schedule information if found, null otherwise</returns>
    Task<VeterinarianScheduleDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all veterinarian schedules in the system.
    /// Can filter to show only available schedules.
    /// </summary>
    /// <param name="availableOnly">If true, returns only available schedules</param>
    /// <returns>List of all schedules matching the criteria</returns>
    Task<IEnumerable<VeterinarianScheduleDto>> GetAllAsync(bool availableOnly = false);

    /// <summary>
    /// Gets all schedules for a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of schedules for the veterinarian</returns>
    Task<IEnumerable<VeterinarianScheduleDto>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets schedules for a specific day of the week.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week (0=Sunday, 6=Saturday)</param>
    /// <returns>List of schedules for the specified day</returns>
    Task<IEnumerable<VeterinarianScheduleDto>> GetByDayOfWeekAsync(int dayOfWeek);

    /// <summary>
    /// Creates a new veterinarian schedule.
    /// Validates that a schedule doesn't already exist for this vet on this day.
    /// </summary>
    /// <param name="createDto">Information for the new schedule</param>
    /// <returns>The newly created schedule with ID assigned</returns>
    Task<VeterinarianScheduleDto> CreateAsync(CreateVeterinarianScheduleDto createDto);

    /// <summary>
    /// Updates an existing veterinarian schedule's information.
    /// </summary>
    /// <param name="id">The ID of the schedule to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated schedule information</returns>
    Task<VeterinarianScheduleDto> UpdateAsync(Guid id, UpdateVeterinarianScheduleDto updateDto);

    /// <summary>
    /// Permanently deletes a veterinarian schedule from the system.
    /// Use with caution - consider marking as unavailable instead.
    /// </summary>
    /// <param name="id">The ID of the schedule to delete</param>
    Task DeleteAsync(Guid id);
}
