// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Interface for user data operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Identity.Domain.Entities;

namespace PetCareNexus.Identity.Infrastructure.Repositories;

/// <summary>
/// Defines operations for managing user data in the database.
/// This is a contract that specifies what operations are available for users.
/// The actual implementation is in UserRepository class.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Gets a user by their unique ID.
    /// Returns null if no user is found.
    /// </summary>
    /// <param name="id">The user's unique identifier</param>
    /// <returns>The user object, or null if not found</returns>
    Task<User?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets a user by their email address.
    /// Used primarily for login purposes.
    /// Returns null if no user is found with that email.
    /// </summary>
    /// <param name="email">The user's email address</param>
    /// <returns>The user object with their roles, or null if not found</returns>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// Gets all users in the system.
    /// Optionally includes only active users.
    /// </summary>
    /// <param name="activeOnly">If true, returns only active users</param>
    /// <returns>List of all users (or just active ones)</returns>
    Task<IEnumerable<User>> GetAllAsync(bool activeOnly = false);

    /// <summary>
    /// Searches for users by name, email, or phone number.
    /// Useful for the user search feature.
    /// </summary>
    /// <param name="searchTerm">Text to search for</param>
    /// <returns>List of matching users</returns>
    Task<IEnumerable<User>> SearchAsync(string searchTerm);

    /// <summary>
    /// Adds a new user to the database.
    /// </summary>
    /// <param name="user">The user object to add</param>
    /// <returns>The added user with database-generated values</returns>
    Task<User> AddAsync(User user);

    /// <summary>
    /// Updates an existing user's information.
    /// </summary>
    /// <param name="user">The user object with updated values</param>
    /// <returns>The updated user</returns>
    Task<User> UpdateAsync(User user);

    /// <summary>
    /// Deletes a user from the database.
    /// This is a permanent operation.
    /// Consider using soft delete (setting IsActive to false) instead.
    /// </summary>
    /// <param name="id">The ID of the user to delete</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Checks if a user exists with the given email.
    /// Useful for preventing duplicate email addresses during registration.
    /// </summary>
    /// <param name="email">The email address to check</param>
    /// <param name="excludeUserId">Optional: exclude a specific user from the check (useful for updates)</param>
    /// <returns>True if the email exists, false otherwise</returns>
    Task<bool> EmailExistsAsync(string email, Guid? excludeUserId = null);

    /// <summary>
    /// Records a failed login attempt for a user.
    /// Increments the failed login counter and may lock the account.
    /// </summary>
    /// <param name="userId">The user's ID</param>
    Task RecordFailedLoginAttemptAsync(Guid userId);

    /// <summary>
    /// Resets failed login attempts to zero.
    /// Called after a successful login.
    /// </summary>
    /// <param name="userId">The user's ID</param>
    Task ResetFailedLoginAttemptsAsync(Guid userId);

    /// <summary>
    /// Updates the user's last login date to current time.
    /// </summary>
    /// <param name="userId">The user's ID</param>
    Task UpdateLastLoginDateAsync(Guid userId);
}
