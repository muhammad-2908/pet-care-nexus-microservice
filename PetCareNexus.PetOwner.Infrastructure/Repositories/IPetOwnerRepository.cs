// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for PetOwner entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.PetOwner.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for pet owners.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with pet owner data.
/// </summary>
public interface IPetOwnerRepository
{
    /// <summary>
    /// Retrieves a single pet owner by their unique ID.
    /// Returns null if no owner with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the pet owner</param>
    /// <returns>The pet owner if found, otherwise null</returns>
    Task<Domain.Entities.PetOwner?> GetByIdAsync(Guid id);

    /// <summary>
    /// Retrieves a pet owner by their email address.
    /// Useful for checking if an email already exists or finding an owner by email.
    /// Returns null if no owner with that email exists.
    /// </summary>
    /// <param name="email">The email address to search for</param>
    /// <returns>The pet owner if found, otherwise null</returns>
    Task<Domain.Entities.PetOwner?> GetByEmailAsync(string email);

    /// <summary>
    /// Gets all pet owners in the system.
    /// Can optionally filter to only active owners (excluding inactive accounts).
    /// </summary>
    /// <param name="activeOnly">If true, only returns active pet owners</param>
    /// <returns>List of all pet owners matching the criteria</returns>
    Task<IEnumerable<Domain.Entities.PetOwner>> GetAllAsync(bool activeOnly = false);

    /// <summary>
    /// Searches for pet owners by name, email, or phone number.
    /// Useful for the front desk when they need to find an owner quickly.
    /// </summary>
    /// <param name="searchTerm">Text to search for in name, email, or phone</param>
    /// <returns>List of pet owners matching the search criteria</returns>
    Task<IEnumerable<Domain.Entities.PetOwner>> SearchAsync(string searchTerm);

    /// <summary>
    /// Adds a new pet owner to the database.
    /// </summary>
    /// <param name="petOwner">The pet owner to add</param>
    /// <returns>The newly created pet owner with ID assigned</returns>
    Task<Domain.Entities.PetOwner> AddAsync(Domain.Entities.PetOwner petOwner);

    /// <summary>
    /// Updates an existing pet owner's information.
    /// </summary>
    /// <param name="petOwner">The pet owner with updated information</param>
    /// <returns>The updated pet owner</returns>
    Task<Domain.Entities.PetOwner> UpdateAsync(Domain.Entities.PetOwner petOwner);

    /// <summary>
    /// Permanently deletes a pet owner from the database.
    /// Use with caution - this cannot be undone.
    /// Consider marking as inactive instead of deleting.
    /// </summary>
    /// <param name="id">The ID of the pet owner to delete</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Checks if an email address is already in use by another pet owner.
    /// Useful for validation before creating or updating an owner.
    /// </summary>
    /// <param name="email">The email address to check</param>
    /// <param name="excludeId">Optional ID to exclude from check (for updates)</param>
    /// <returns>True if email exists, false otherwise</returns>
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null);
}
