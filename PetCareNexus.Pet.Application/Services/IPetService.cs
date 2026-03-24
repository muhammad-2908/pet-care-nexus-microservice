// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for pet business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Pet.Application.DTOs;

namespace PetCareNexus.Pet.Application.Services;

/// <summary>
/// Interface defining business logic operations for pets.
/// This is the contract that defines what operations we can perform on pet data.
/// Think of it as the "menu" of business operations available for pets.
/// </summary>
public interface IPetService
{
    /// <summary>
    /// Gets a single pet by their unique ID.
    /// Returns null if the pet doesn't exist.
    /// </summary>
    /// <param name="id">The unique identifier of the pet</param>
    /// <param name="includeRelated">If true, includes allergies and vaccinations</param>
    /// <returns>Pet information if found, null otherwise</returns>
    Task<PetDto?> GetByIdAsync(Guid id, bool includeRelated = false);

    /// <summary>
    /// Gets all pets in the system.
    /// Can filter to show only active pets.
    /// </summary>
    /// <param name="activeOnly">If true, returns only active pets</param>
    /// <returns>List of all pets matching the criteria</returns>
    Task<IEnumerable<PetDto>> GetAllAsync(bool activeOnly = false);

    /// <summary>
    /// Gets all pets belonging to a specific owner.
    /// </summary>
    /// <param name="ownerId">The ID of the pet owner</param>
    /// <param name="activeOnly">If true, returns only active pets</param>
    /// <returns>List of pets belonging to the owner</returns>
    Task<IEnumerable<PetDto>> GetByOwnerIdAsync(Guid ownerId, bool activeOnly = true);

    /// <summary>
    /// Searches for pets by name, species, or breed.
    /// Useful for quickly finding a pet.
    /// </summary>
    /// <param name="searchTerm">Text to search for</param>
    /// <returns>List of pets matching the search</returns>
    Task<IEnumerable<PetDto>> SearchAsync(string searchTerm);

    /// <summary>
    /// Registers a new pet in the system.
    /// Validates that microchip doesn't already exist if provided.
    /// </summary>
    /// <param name="createDto">Information for the new pet</param>
    /// <returns>The newly created pet with ID assigned</returns>
    Task<PetDto> CreateAsync(CreatePetDto createDto);

    /// <summary>
    /// Updates an existing pet's information.
    /// </summary>
    /// <param name="id">The ID of the pet to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated pet information</returns>
    Task<PetDto> UpdateAsync(Guid id, UpdatePetDto updateDto);

    /// <summary>
    /// Permanently deletes a pet from the system.
    /// Use with caution - consider marking as inactive instead.
    /// </summary>
    /// <param name="id">The ID of the pet to delete</param>
    Task DeleteAsync(Guid id);
}
