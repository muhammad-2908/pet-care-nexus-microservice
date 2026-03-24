// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for appointment business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Services;

/// <summary>
/// Interface defining business logic operations for appointments.
/// This is the contract that defines what operations we can perform on appointment data.
/// Think of it as the "menu" of business operations available for appointments.
/// </summary>
public interface IAppointmentService
{
    /// <summary>
    /// Gets a single appointment by its unique ID.
    /// Returns null if the appointment doesn't exist.
    /// </summary>
    /// <param name="id">The unique identifier of the appointment</param>
    /// <returns>Appointment information if found, null otherwise</returns>
    Task<AppointmentDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all appointments in the system.
    /// Can filter by status.
    /// </summary>
    /// <param name="status">Optional status filter</param>
    /// <returns>List of all appointments matching the criteria</returns>
    Task<IEnumerable<AppointmentDto>> GetAllAsync(string? status = null);

    /// <summary>
    /// Gets appointments for a specific pet.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of appointments for the pet</returns>
    Task<IEnumerable<AppointmentDto>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets appointments for a specific owner.
    /// </summary>
    /// <param name="ownerId">The ID of the pet owner</param>
    /// <returns>List of appointments for the owner</returns>
    Task<IEnumerable<AppointmentDto>> GetByOwnerIdAsync(Guid ownerId);

    /// <summary>
    /// Gets appointments for a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of appointments for the veterinarian</returns>
    Task<IEnumerable<AppointmentDto>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets appointments for a specific date.
    /// </summary>
    /// <param name="date">The date to retrieve appointments for</param>
    /// <returns>List of appointments for the specified date</returns>
    Task<IEnumerable<AppointmentDto>> GetByDateAsync(DateTime date);

    /// <summary>
    /// Gets appointments within a date range.
    /// </summary>
    /// <param name="startDate">The start date of the range</param>
    /// <param name="endDate">The end date of the range</param>
    /// <returns>List of appointments within the date range</returns>
    Task<IEnumerable<AppointmentDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Creates a new appointment.
    /// Validates that there are no scheduling conflicts.
    /// </summary>
    /// <param name="createDto">Information for the new appointment</param>
    /// <returns>The newly created appointment with ID assigned</returns>
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto createDto);

    /// <summary>
    /// Updates an existing appointment's information.
    /// </summary>
    /// <param name="id">The ID of the appointment to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated appointment information</returns>
    Task<AppointmentDto> UpdateAsync(Guid id, UpdateAppointmentDto updateDto);

    /// <summary>
    /// Permanently deletes an appointment from the system.
    /// Use with caution - consider marking as cancelled instead.
    /// </summary>
    /// <param name="id">The ID of the appointment to delete</param>
    Task DeleteAsync(Guid id);
}
