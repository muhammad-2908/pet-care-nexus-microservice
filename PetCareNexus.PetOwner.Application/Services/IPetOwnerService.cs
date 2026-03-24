// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for pet owner business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.PetOwner.Application.DTOs;

namespace PetCareNexus.PetOwner.Application.Services;

/// <summary>
/// Interface defining business logic operations for pet owners.
/// This is the contract that defines what operations we can perform on pet owner data.
/// Think of it as the "menu" of business operations available for pet owners.
/// </summary>
public interface IPetOwnerService
{
    /// <summary>
    /// Gets a single pet owner by their unique ID.
    /// Returns null if the owner doesn't exist.
    /// </summary>
    /// <param name="id">The unique identifier of the pet owner</param>
    /// <returns>Pet owner information if found, null otherwise</returns>
    Task<PetOwnerDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all pet owners in the system.
    /// Can filter to show only active owners.
    /// </summary>
    /// <param name="activeOnly">If true, returns only active owners</param>
    /// <returns>List of all pet owners matching the criteria</returns>
    Task<IEnumerable<PetOwnerDto>> GetAllAsync(bool activeOnly = false);

    /// <summary>
    /// Searches for pet owners by name, email, or phone.
    /// Useful for quickly finding an owner at the front desk.
    /// </summary>
    /// <param name="searchTerm">Text to search for</param>
    /// <returns>List of pet owners matching the search</returns>
    Task<IEnumerable<PetOwnerDto>> SearchAsync(string searchTerm);

    /// <summary>
    /// Registers a new pet owner in the system.
    /// Validates that the email doesn't already exist.
    /// </summary>
    /// <param name="createDto">Information for the new pet owner</param>
    /// <returns>The newly created pet owner with ID assigned</returns>
    Task<PetOwnerDto> CreateAsync(CreatePetOwnerDto createDto);

    /// <summary>
    /// Updates an existing pet owner's information.
    /// </summary>
    /// <param name="id">The ID of the owner to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated pet owner information</returns>
    Task<PetOwnerDto> UpdateAsync(Guid id, UpdatePetOwnerDto updateDto);

    /// <summary>
    /// Permanently deletes a pet owner from the system.
    /// Use with caution - consider marking as inactive instead.
    /// </summary>
    /// <param name="id">The ID of the owner to delete</param>
    Task DeleteAsync(Guid id);
}
