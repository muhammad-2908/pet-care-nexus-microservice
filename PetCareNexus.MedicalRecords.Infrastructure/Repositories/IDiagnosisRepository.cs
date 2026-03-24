// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Diagnosis entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for diagnoses.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with diagnosis data.
/// </summary>
public interface IDiagnosisRepository
{
    /// <summary>
    /// Retrieves a single diagnosis by its unique ID.
    /// Returns null if no diagnosis with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the diagnosis</param>
    /// <returns>The diagnosis if found, otherwise null</returns>
    Task<Diagnosis?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all diagnoses in the system.
    /// </summary>
    /// <returns>List of all diagnoses</returns>
    Task<IEnumerable<Diagnosis>> GetAllAsync();

    /// <summary>
    /// Gets all diagnoses for a specific examination.
    /// Useful for viewing all diagnoses made during a single visit.
    /// </summary>
    /// <param name="examinationId">The ID of the examination</param>
    /// <returns>List of diagnoses for the specified examination</returns>
    Task<IEnumerable<Diagnosis>> GetByExaminationIdAsync(Guid examinationId);

    /// <summary>
    /// Searches for diagnoses by diagnosis code.
    /// Useful for tracking specific conditions across all patients.
    /// </summary>
    /// <param name="code">The diagnosis code to search for</param>
    /// <returns>List of diagnoses matching the code</returns>
    Task<IEnumerable<Diagnosis>> GetByDiagnosisCodeAsync(string code);

    /// <summary>
    /// Adds a new diagnosis to the database.
    /// </summary>
    /// <param name="diagnosis">The diagnosis to add</param>
    /// <returns>The newly created diagnosis with ID assigned</returns>
    Task<Diagnosis> AddAsync(Diagnosis diagnosis);

    /// <summary>
    /// Updates an existing diagnosis's information.
    /// </summary>
    /// <param name="diagnosis">The diagnosis with updated information</param>
    /// <returns>The updated diagnosis</returns>
    Task<Diagnosis> UpdateAsync(Diagnosis diagnosis);

    /// <summary>
    /// Permanently deletes a diagnosis from the database.
    /// Use with caution - this cannot be undone.
    /// </summary>
    /// <param name="id">The ID of the diagnosis to delete</param>
    Task DeleteAsync(Guid id);
}
