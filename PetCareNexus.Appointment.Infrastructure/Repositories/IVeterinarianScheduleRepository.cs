// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for VeterinarianSchedule entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Appointment.Domain.Entities;

namespace PetCareNexus.Appointment.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for veterinarian schedules.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with veterinarian schedule data.
/// </summary>
public interface IVeterinarianScheduleRepository
{
    /// <summary>
    /// Retrieves a single veterinarian schedule by its unique ID.
    /// Returns null if no schedule with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the schedule</param>
    /// <returns>The schedule if found, otherwise null</returns>
    Task<VeterinarianSchedule?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all veterinarian schedules in the system.
    /// Can optionally filter to only available schedules.
    /// </summary>
    /// <param name="availableOnly">If true, returns only available schedules</param>
    /// <returns>List of all schedules matching the criteria</returns>
    Task<IEnumerable<VeterinarianSchedule>> GetAllAsync(bool availableOnly = false);

    /// <summary>
    /// Gets all schedules for a specific veterinarian.
    /// Useful for viewing a vet's complete weekly schedule.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of schedules for the veterinarian</returns>
    Task<IEnumerable<VeterinarianSchedule>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets schedules for a specific day of the week.
    /// Useful for finding which vets work on a particular day.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week (0=Sunday, 6=Saturday)</param>
    /// <returns>List of schedules for the specified day</returns>
    Task<IEnumerable<VeterinarianSchedule>> GetByDayOfWeekAsync(int dayOfWeek);

    /// <summary>
    /// Gets the schedule for a specific veterinarian on a specific day.
    /// Returns null if the vet doesn't work on that day.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <param name="dayOfWeek">The day of the week (0=Sunday, 6=Saturday)</param>
    /// <returns>The schedule if found, otherwise null</returns>
    Task<VeterinarianSchedule?> GetByVeterinarianAndDayAsync(Guid veterinarianId, int dayOfWeek);

    /// <summary>
    /// Checks if a schedule already exists for a veterinarian on a specific day.
    /// Useful for preventing duplicate schedule entries.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <param name="dayOfWeek">The day of the week (0=Sunday, 6=Saturday)</param>
    /// <param name="excludeId">Optional schedule ID to exclude from check (for updates)</param>
    /// <returns>True if schedule exists, false otherwise</returns>
    Task<bool> ExistsAsync(Guid veterinarianId, int dayOfWeek, Guid? excludeId = null);

    /// <summary>
    /// Adds a new veterinarian schedule to the database.
    /// </summary>
    /// <param name="schedule">The schedule to add</param>
    /// <returns>The newly created schedule with ID assigned</returns>
    Task<VeterinarianSchedule> AddAsync(VeterinarianSchedule schedule);

    /// <summary>
    /// Updates an existing veterinarian schedule's information.
    /// </summary>
    /// <param name="schedule">The schedule with updated information</param>
    /// <returns>The updated schedule</returns>
    Task<VeterinarianSchedule> UpdateAsync(VeterinarianSchedule schedule);

    /// <summary>
    /// Permanently deletes a veterinarian schedule from the database.
    /// Use with caution - consider marking as unavailable instead of deleting.
    /// </summary>
    /// <param name="id">The ID of the schedule to delete</param>
    Task DeleteAsync(Guid id);
}
