// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Appointment entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Appointment.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for appointments.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with appointment data.
/// </summary>
public interface IAppointmentRepository
{
    /// <summary>
    /// Retrieves a single appointment by its unique ID.
    /// Returns null if no appointment with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the appointment</param>
    /// <returns>The appointment if found, otherwise null</returns>
    Task<Domain.Entities.Appointment?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all appointments in the system.
    /// Can optionally filter by status.
    /// </summary>
    /// <param name="status">Optional status filter (e.g., "Scheduled", "Completed")</param>
    /// <returns>List of all appointments matching the criteria</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetAllAsync(string? status = null);

    /// <summary>
    /// Gets appointments for a specific pet.
    /// Useful for viewing a pet's appointment history.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of appointments for the pet</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets appointments for a specific owner.
    /// Useful for viewing all appointments for an owner's pets.
    /// </summary>
    /// <param name="ownerId">The ID of the pet owner</param>
    /// <returns>List of appointments for the owner</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetByOwnerIdAsync(Guid ownerId);

    /// <summary>
    /// Gets appointments for a specific veterinarian.
    /// Useful for viewing a vet's schedule.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of appointments for the veterinarian</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets appointments for a specific date.
    /// Useful for viewing the clinic's daily schedule.
    /// </summary>
    /// <param name="date">The date to retrieve appointments for</param>
    /// <returns>List of appointments for the specified date</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetByDateAsync(DateTime date);

    /// <summary>
    /// Gets appointments within a date range.
    /// Useful for viewing appointments for a week or month.
    /// </summary>
    /// <param name="startDate">The start date of the range</param>
    /// <param name="endDate">The end date of the range</param>
    /// <returns>List of appointments within the date range</returns>
    Task<IEnumerable<Domain.Entities.Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Checks for scheduling conflicts for a veterinarian.
    /// Returns true if the vet has another appointment during the specified time.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <param name="appointmentDate">The date of the appointment</param>
    /// <param name="startTime">The start time of the appointment</param>
    /// <param name="endTime">The end time of the appointment</param>
    /// <param name="excludeAppointmentId">Optional appointment ID to exclude (for updates)</param>
    /// <returns>True if there's a conflict, false otherwise</returns>
    Task<bool> HasConflictAsync(Guid veterinarianId, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, Guid? excludeAppointmentId = null);

    /// <summary>
    /// Adds a new appointment to the database.
    /// </summary>
    /// <param name="appointment">The appointment to add</param>
    /// <returns>The newly created appointment with ID assigned</returns>
    Task<Domain.Entities.Appointment> AddAsync(Domain.Entities.Appointment appointment);

    /// <summary>
    /// Updates an existing appointment's information.
    /// </summary>
    /// <param name="appointment">The appointment with updated information</param>
    /// <returns>The updated appointment</returns>
    Task<Domain.Entities.Appointment> UpdateAsync(Domain.Entities.Appointment appointment);

    /// <summary>
    /// Permanently deletes an appointment from the database.
    /// Use with caution - consider marking as cancelled instead of deleting.
    /// </summary>
    /// <param name="id">The ID of the appointment to delete</param>
    Task DeleteAsync(Guid id);
}
