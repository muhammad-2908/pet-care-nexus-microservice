// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Prescription entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for prescriptions.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with prescription data.
/// </summary>
public interface IPrescriptionRepository
{
    /// <summary>
    /// Retrieves a single prescription by its unique ID.
    /// Returns null if no prescription with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the prescription</param>
    /// <returns>The prescription if found, otherwise null</returns>
    Task<Prescription?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all prescriptions in the system.
    /// </summary>
    /// <returns>List of all prescriptions</returns>
    Task<IEnumerable<Prescription>> GetAllAsync();

    /// <summary>
    /// Gets all prescriptions for a specific examination.
    /// Useful for viewing all medications prescribed during a single visit.
    /// </summary>
    /// <param name="examinationId">The ID of the examination</param>
    /// <returns>List of prescriptions for the specified examination</returns>
    Task<IEnumerable<Prescription>> GetByExaminationIdAsync(Guid examinationId);

    /// <summary>
    /// Gets prescriptions by their status (Active, Completed, Discontinued).
    /// Useful for tracking active medications or reviewing completed prescriptions.
    /// </summary>
    /// <param name="status">The status to filter by</param>
    /// <returns>List of prescriptions with the specified status</returns>
    Task<IEnumerable<Prescription>> GetByStatusAsync(string status);

    /// <summary>
    /// Gets prescriptions expiring within a specific date range.
    /// Useful for identifying prescriptions that need refills soon.
    /// </summary>
    /// <param name="startDate">Start of the date range</param>
    /// <param name="endDate">End of the date range</param>
    /// <returns>List of prescriptions expiring within the date range</returns>
    Task<IEnumerable<Prescription>> GetExpiringInRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Adds a new prescription to the database.
    /// </summary>
    /// <param name="prescription">The prescription to add</param>
    /// <returns>The newly created prescription with ID assigned</returns>
    Task<Prescription> AddAsync(Prescription prescription);

    /// <summary>
    /// Updates an existing prescription's information.
    /// </summary>
    /// <param name="prescription">The prescription with updated information</param>
    /// <returns>The updated prescription</returns>
    Task<Prescription> UpdateAsync(Prescription prescription);

    /// <summary>
    /// Permanently deletes a prescription from the database.
    /// Use with caution - this cannot be undone.
    /// </summary>
    /// <param name="id">The ID of the prescription to delete</param>
    Task DeleteAsync(Guid id);
}
