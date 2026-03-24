// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Pet entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for pets.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with pet data.
/// </summary>
public interface IPetRepository
{
    /// <summary>
    /// Retrieves a single pet by their unique ID.
    /// Optionally includes related data (allergies, vaccinations).
    /// Returns null if no pet with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the pet</param>
    /// <param name="includeRelated">If true, includes allergies and vaccinations</param>
    /// <returns>The pet if found, otherwise null</returns>
    Task<Domain.Entities.Pet?> GetByIdAsync(Guid id, bool includeRelated = false);

    /// <summary>
    /// Retrieves a pet by their microchip number.
    /// Microchip numbers are unique identifiers for lost pet recovery.
    /// Returns null if no pet with that microchip exists.
    /// </summary>
    /// <param name="microchipNumber">The microchip identification number</param>
    /// <returns>The pet if found, otherwise null</returns>
    Task<Domain.Entities.Pet?> GetByMicrochipAsync(string microchipNumber);

    /// <summary>
    /// Gets all pets in the system.
    /// Can optionally filter to only active pets (excluding inactive/deceased).
    /// </summary>
    /// <param name="activeOnly">If true, only returns active pets</param>
    /// <returns>List of all pets matching the criteria</returns>
    Task<IEnumerable<Domain.Entities.Pet>> GetAllAsync(bool activeOnly = false);

    /// <summary>
    /// Gets all pets belonging to a specific owner.
    /// Useful when displaying an owner's pets in the UI.
    /// </summary>
    /// <param name="ownerId">The ID of the pet owner</param>
    /// <param name="activeOnly">If true, only returns active pets</param>
    /// <returns>List of pets belonging to the owner</returns>
    Task<IEnumerable<Domain.Entities.Pet>> GetByOwnerIdAsync(Guid ownerId, bool activeOnly = true);

    /// <summary>
    /// Searches for pets by name, species, or breed.
    /// Useful for quickly finding a pet at the front desk.
    /// </summary>
    /// <param name="searchTerm">Text to search for in name, species, or breed</param>
    /// <returns>List of pets matching the search criteria</returns>
    Task<IEnumerable<Domain.Entities.Pet>> SearchAsync(string searchTerm);

    /// <summary>
    /// Adds a new pet to the database.
    /// </summary>
    /// <param name="pet">The pet to add</param>
    /// <returns>The newly created pet with ID assigned</returns>
    Task<Domain.Entities.Pet> AddAsync(Domain.Entities.Pet pet);

    /// <summary>
    /// Updates an existing pet's information.
    /// </summary>
    /// <param name="pet">The pet with updated information</param>
    /// <returns>The updated pet</returns>
    Task<Domain.Entities.Pet> UpdateAsync(Domain.Entities.Pet pet);

    /// <summary>
    /// Permanently deletes a pet from the database.
    /// Use with caution - this cannot be undone.
    /// Consider marking as inactive instead of deleting.
    /// </summary>
    /// <param name="id">The ID of the pet to delete</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Checks if a microchip number is already registered in the system.
    /// Useful for validation before creating or updating a pet.
    /// </summary>
    /// <param name="microchipNumber">The microchip number to check</param>
    /// <param name="excludeId">Optional ID to exclude from check (for updates)</param>
    /// <returns>True if microchip exists, false otherwise</returns>
    Task<bool> MicrochipExistsAsync(string microchipNumber, Guid? excludeId = null);
}
