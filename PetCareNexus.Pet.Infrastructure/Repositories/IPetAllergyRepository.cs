// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for PetAllergy entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Pet.Domain.Entities;

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for pet allergies.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with pet allergy data.
/// </summary>
public interface IPetAllergyRepository
{
    /// <summary>
    /// Retrieves a single pet allergy by its unique ID.
    /// Returns null if no allergy with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the allergy</param>
    /// <returns>The allergy if found, otherwise null</returns>
    Task<PetAllergy?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all allergies in the system.
    /// </summary>
    /// <returns>List of all pet allergies</returns>
    Task<IEnumerable<PetAllergy>> GetAllAsync();

    /// <summary>
    /// Gets all allergies for a specific pet.
    /// This is commonly used to display a pet's allergy information during visits.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of allergies for the pet</returns>
    Task<IEnumerable<PetAllergy>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets allergies by severity level across all pets.
    /// Useful for reports on severe allergies that require special attention.
    /// </summary>
    /// <param name="severity">The severity level to filter by</param>
    /// <returns>List of allergies matching the severity</returns>
    Task<IEnumerable<PetAllergy>> GetBySeverityAsync(string severity);

    /// <summary>
    /// Adds a new pet allergy to the database.
    /// </summary>
    /// <param name="allergy">The allergy to add</param>
    /// <returns>The newly created allergy with ID assigned</returns>
    Task<PetAllergy> AddAsync(PetAllergy allergy);

    /// <summary>
    /// Updates an existing pet allergy's information.
    /// </summary>
    /// <param name="allergy">The allergy with updated information</param>
    /// <returns>The updated allergy</returns>
    Task<PetAllergy> UpdateAsync(PetAllergy allergy);

    /// <summary>
    /// Permanently deletes a pet allergy from the database.
    /// Used when an allergy is no longer applicable or was recorded in error.
    /// </summary>
    /// <param name="id">The ID of the allergy to delete</param>
    Task DeleteAsync(Guid id);
}
