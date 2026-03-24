// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Examination entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for examinations.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with examination data.
/// </summary>
public interface IExaminationRepository
{
    /// <summary>
    /// Retrieves a single examination by its unique ID.
    /// Includes related diagnoses, prescriptions, and treatment plans.
    /// Returns null if no examination with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the examination</param>
    /// <returns>The examination if found, otherwise null</returns>
    Task<Examination?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all examinations in the system.
    /// Results are sorted by examination date in descending order (most recent first).
    /// </summary>
    /// <returns>List of all examinations</returns>
    Task<IEnumerable<Examination>> GetAllAsync();

    /// <summary>
    /// Gets all examinations for a specific pet.
    /// Useful for viewing a pet's complete medical history.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of examinations for the specified pet</returns>
    Task<IEnumerable<Examination>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets all examinations performed by a specific veterinarian.
    /// Useful for reviewing a vet's caseload.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of examinations performed by the specified veterinarian</returns>
    Task<IEnumerable<Examination>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets the examination associated with a specific appointment.
    /// Returns null if no examination exists for that appointment.
    /// </summary>
    /// <param name="appointmentId">The ID of the appointment</param>
    /// <returns>The examination if found, otherwise null</returns>
    Task<Examination?> GetByAppointmentIdAsync(Guid appointmentId);

    /// <summary>
    /// Gets examinations within a specific date range.
    /// Useful for reporting and analytics.
    /// </summary>
    /// <param name="startDate">Start of the date range</param>
    /// <param name="endDate">End of the date range</param>
    /// <returns>List of examinations within the date range</returns>
    Task<IEnumerable<Examination>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Adds a new examination to the database.
    /// </summary>
    /// <param name="examination">The examination to add</param>
    /// <returns>The newly created examination with ID assigned</returns>
    Task<Examination> AddAsync(Examination examination);

    /// <summary>
    /// Updates an existing examination's information.
    /// </summary>
    /// <param name="examination">The examination with updated information</param>
    /// <returns>The updated examination</returns>
    Task<Examination> UpdateAsync(Examination examination);

    /// <summary>
    /// Permanently deletes an examination from the database.
    /// This will also delete all associated diagnoses, prescriptions, and treatment plans (cascade delete).
    /// Use with caution - this cannot be undone.
    /// </summary>
    /// <param name="id">The ID of the examination to delete</param>
    Task DeleteAsync(Guid id);
}
