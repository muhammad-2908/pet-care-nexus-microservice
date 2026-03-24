// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Generic repository base implementation using Entity Framework
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Shared.Common;

namespace PetCareNexus.Shared.Infrastructure.Repositories;

/// <summary>
/// Base implementation of the repository pattern using Entity Framework Core.
/// This provides common database operations that all repositories can use.
/// Other repositories can inherit from this to get standard CRUD functionality for free.
/// </summary>
/// <typeparam name="T">The type of entity this repository manages</typeparam>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// The database context used to interact with the database.
    /// This is the bridge between our code and the database.
    /// </summary>
    protected readonly DbContext _context;

    /// <summary>
    /// The database set (table) for this entity type.
    /// Think of this as representing a specific table in the database.
    /// </summary>
    protected readonly DbSet<T> _dbSet;

    /// <summary>
    /// Creates a new repository instance.
    /// </summary>
    /// <param name="context">The database context to use</param>
    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    /// <summary>
    /// Retrieves a single record by its ID.
    /// </summary>
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <summary>
    /// Retrieves all records from the database.
    /// </summary>
    public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves a paginated list of records.
    /// Skips earlier pages and takes only the requested page size.
    /// </summary>
    public virtual async Task<(List<T> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Get total count of all records
        var totalCount = await _dbSet.CountAsync(cancellationToken);

        // Calculate how many records to skip based on page number
        var itemsToSkip = (pageNumber - 1) * pageSize;

        // Get the records for this specific page
        var items = await _dbSet
            .Skip(itemsToSkip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <summary>
    /// Adds a new record to the database.
    /// Sets the creation date automatically.
    /// </summary>
    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        // Make sure creation date is set
        if (entity.CreatedDate == default)
        {
            entity.CreatedDate = DateTime.UtcNow;
        }

        // Add the entity to the database context
        await _dbSet.AddAsync(entity, cancellationToken);

        // Save changes to the database
        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    /// <summary>
    /// Updates an existing record in the database.
    /// Sets the update date automatically.
    /// </summary>
    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        // Set the update date
        entity.UpdatedDate = DateTime.UtcNow;

        // Mark the entity as modified
        _context.Entry(entity).State = EntityState.Modified;

        // Save changes to the database
        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    /// <summary>
    /// Permanently removes a record from the database.
    /// </summary>
    public virtual async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Find the record
        var entity = await GetByIdAsync(id, cancellationToken);

        // If not found, return false
        if (entity == null)
        {
            return false;
        }

        // Remove the entity
        _dbSet.Remove(entity);

        // Save changes
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    /// <summary>
    /// Checks if a record exists with the given ID.
    /// More efficient than loading the full record.
    /// </summary>
    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>
    /// Returns the total number of records in the table.
    /// </summary>
    public virtual async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }
}
