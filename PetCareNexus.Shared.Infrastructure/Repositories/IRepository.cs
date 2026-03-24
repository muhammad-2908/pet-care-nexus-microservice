// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Generic repository interface for data access operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Shared.Infrastructure.Repositories;

/// <summary>
/// Generic repository interface that defines common database operations.
/// This provides a standard way to work with any type of data in our system.
/// Think of this as a template for all data access - whether it's pets, owners, or appointments.
/// </summary>
/// <typeparam name="T">The type of entity this repository manages (must inherit from BaseEntity)</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Retrieves a single record by its unique identifier.
    /// </summary>
    /// <param name="id">The unique ID of the record to find</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>The found record, or null if not found</returns>
    /// <example>
    /// var pet = await repository.GetByIdAsync(petId);
    /// if (pet == null)
    /// {
    ///     // Pet not found
    /// }
    /// </example>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all records from the database.
    /// Warning: Use with caution on large datasets - consider using pagination instead.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>List of all records</returns>
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a paginated list of records.
    /// This is better than GetAllAsync when dealing with lots of data.
    /// </summary>
    /// <param name="pageNumber">Which page to retrieve (starts at 1)</param>
    /// <param name="pageSize">How many records per page</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>A page of records with pagination information</returns>
    /// <example>
    /// var page = await repository.GetPagedAsync(pageNumber: 1, pageSize: 20);
    /// // Returns first 20 records
    /// </example>
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new record to the database.
    /// </summary>
    /// <param name="entity">The record to add</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>The added record with its new ID and timestamps filled in</returns>
    /// <example>
    /// var newPet = new Pet { Name = "Fluffy", Species = "Cat" };
    /// var savedPet = await repository.AddAsync(newPet);
    /// // savedPet now has an ID and CreatedDate
    /// </example>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing record in the database.
    /// </summary>
    /// <param name="entity">The record with updated values</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>The updated record</returns>
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a record from the database permanently.
    /// </summary>
    /// <param name="id">The ID of the record to delete</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>True if deleted successfully, false if record not found</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a record with the given ID exists.
    /// Faster than retrieving the full record when you only need to know if it exists.
    /// </summary>
    /// <param name="id">The ID to check</param>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>True if exists, false otherwise</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the total number of records.
    /// Useful for pagination to know how many total records exist.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation if needed</param>
    /// <returns>Total number of records</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
