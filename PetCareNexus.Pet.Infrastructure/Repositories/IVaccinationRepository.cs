// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Vaccination entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Pet.Domain.Entities;

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for vaccinations.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with vaccination data.
/// </summary>
public interface IVaccinationRepository
{
    /// <summary>
    /// Retrieves a single vaccination record by its unique ID.
    /// Returns null if no vaccination with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the vaccination</param>
    /// <returns>The vaccination if found, otherwise null</returns>
    Task<Vaccination?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all vaccination records in the system.
    /// </summary>
    /// <returns>List of all vaccinations</returns>
    Task<IEnumerable<Vaccination>> GetAllAsync();

    /// <summary>
    /// Gets all vaccination records for a specific pet.
    /// This is commonly used to display a pet's vaccination history during visits.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of vaccinations for the pet</returns>
    Task<IEnumerable<Vaccination>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets vaccinations that are due or overdue.
    /// Useful for generating reminder lists or reports.
    /// </summary>
    /// <param name="asOfDate">The date to check against (defaults to today)</param>
    /// <returns>List of vaccinations that are due</returns>
    Task<IEnumerable<Vaccination>> GetDueVaccinationsAsync(DateTime? asOfDate = null);

    /// <summary>
    /// Gets vaccinations administered by a specific veterinarian.
    /// Useful for tracking which vet administered vaccines.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of vaccinations administered by the vet</returns>
    Task<IEnumerable<Vaccination>> GetByVeterinarianAsync(Guid veterinarianId);

    /// <summary>
    /// Adds a new vaccination record to the database.
    /// </summary>
    /// <param name="vaccination">The vaccination to add</param>
    /// <returns>The newly created vaccination with ID assigned</returns>
    Task<Vaccination> AddAsync(Vaccination vaccination);

    /// <summary>
    /// Updates an existing vaccination record's information.
    /// </summary>
    /// <param name="vaccination">The vaccination with updated information</param>
    /// <returns>The updated vaccination</returns>
    Task<Vaccination> UpdateAsync(Vaccination vaccination);

    /// <summary>
    /// Permanently deletes a vaccination record from the database.
    /// Used when a vaccination was recorded in error.
    /// </summary>
    /// <param name="id">The ID of the vaccination to delete</param>
    Task DeleteAsync(Guid id);
}
