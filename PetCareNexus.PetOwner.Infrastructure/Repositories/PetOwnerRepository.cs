// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for PetOwner entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.PetOwner.Infrastructure.Data;

namespace PetCareNexus.PetOwner.Infrastructure.Repositories;

/// <summary>
/// Implementation of pet owner data access operations.
/// This class handles all database interactions for pet owners using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class PetOwnerRepository : IPetOwnerRepository
{
    private readonly PetOwnerDbContext _context;

    /// <summary>
    /// Creates a new instance of the pet owner repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for pet owner operations</param>
    public PetOwnerRepository(PetOwnerDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single pet owner by their unique ID.
    /// </summary>
    public async Task<Domain.Entities.PetOwner?> GetByIdAsync(Guid id)
    {
        return await _context.PetOwners
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Retrieves a pet owner by their email address.
    /// </summary>
    public async Task<Domain.Entities.PetOwner?> GetByEmailAsync(string email)
    {
        return await _context.PetOwners
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());
    }

    /// <summary>
    /// Gets all pet owners, optionally filtering to only active ones.
    /// Results are sorted alphabetically by last name for easy browsing.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.PetOwner>> GetAllAsync(bool activeOnly = false)
    {
        var query = _context.PetOwners.AsNoTracking();

        // Filter to active owners only if requested
        if (activeOnly)
        {
            query = query.Where(p => p.IsActive);
        }

        // Sort by last name, then first name
        return await query
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync();
    }

    /// <summary>
    /// Searches for pet owners by name, email, or phone number.
    /// The search is case-insensitive and matches partial text.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.PetOwner>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllAsync();
        }

        var lowerSearchTerm = searchTerm.ToLower();

        return await _context.PetOwners
            .AsNoTracking()
            .Where(p =>
                p.FirstName.ToLower().Contains(lowerSearchTerm) ||
                p.LastName.ToLower().Contains(lowerSearchTerm) ||
                p.Email.ToLower().Contains(lowerSearchTerm) ||
                p.PhoneNumber.Contains(searchTerm))
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new pet owner to the database and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.PetOwner> AddAsync(Domain.Entities.PetOwner petOwner)
    {
        await _context.PetOwners.AddAsync(petOwner);
        await _context.SaveChangesAsync();
        return petOwner;
    }

    /// <summary>
    /// Updates an existing pet owner's information and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.PetOwner> UpdateAsync(Domain.Entities.PetOwner petOwner)
    {
        _context.PetOwners.Update(petOwner);
        await _context.SaveChangesAsync();
        return petOwner;
    }

    /// <summary>
    /// Permanently removes a pet owner from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var petOwner = await _context.PetOwners.FindAsync(id);
        if (petOwner != null)
        {
            _context.PetOwners.Remove(petOwner);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Checks if an email address is already registered in the system.
    /// Can exclude a specific owner ID (useful when updating an owner's own email).
    /// </summary>
    public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null)
    {
        var query = _context.PetOwners.AsNoTracking()
            .Where(p => p.Email.ToLower() == email.ToLower());

        // Exclude a specific ID if provided (for update scenarios)
        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
