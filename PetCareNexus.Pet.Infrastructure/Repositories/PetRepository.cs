// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Pet entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Pet.Infrastructure.Data;

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Implementation of pet data access operations.
/// This class handles all database interactions for pets using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class PetRepository : IPetRepository
{
    private readonly PetDbContext _context;

    /// <summary>
    /// Creates a new instance of the pet repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for pet operations</param>
    public PetRepository(PetDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single pet by their unique ID.
    /// Optionally includes related allergies and vaccinations.
    /// </summary>
    public async Task<Domain.Entities.Pet?> GetByIdAsync(Guid id, bool includeRelated = false)
    {
        var query = _context.Pets.AsNoTracking();

        if (includeRelated)
        {
            query = query
                .Include(p => p.Allergies)
                .Include(p => p.Vaccinations);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Retrieves a pet by their microchip number.
    /// </summary>
    public async Task<Domain.Entities.Pet?> GetByMicrochipAsync(string microchipNumber)
    {
        return await _context.Pets
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.MicrochipNumber == microchipNumber);
    }

    /// <summary>
    /// Gets all pets, optionally filtering to only active ones.
    /// Results are sorted alphabetically by name for easy browsing.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Pet>> GetAllAsync(bool activeOnly = false)
    {
        var query = _context.Pets.AsNoTracking();

        // Filter to active pets only if requested
        if (activeOnly)
        {
            query = query.Where(p => p.IsActive);
        }

        // Sort by name
        return await query
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all pets belonging to a specific owner.
    /// Results are sorted alphabetically by name.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Pet>> GetByOwnerIdAsync(Guid ownerId, bool activeOnly = true)
    {
        var query = _context.Pets
            .AsNoTracking()
            .Where(p => p.OwnerId == ownerId);

        // Filter to active pets only if requested
        if (activeOnly)
        {
            query = query.Where(p => p.IsActive);
        }

        // Sort by name
        return await query
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Searches for pets by name, species, or breed.
    /// The search is case-insensitive and matches partial text.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Pet>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllAsync();
        }

        var lowerSearchTerm = searchTerm.ToLower();

        return await _context.Pets
            .AsNoTracking()
            .Where(p =>
                p.Name.ToLower().Contains(lowerSearchTerm) ||
                p.Species.ToLower().Contains(lowerSearchTerm) ||
                (p.Breed != null && p.Breed.ToLower().Contains(lowerSearchTerm)))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new pet to the database and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.Pet> AddAsync(Domain.Entities.Pet pet)
    {
        await _context.Pets.AddAsync(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    /// <summary>
    /// Updates an existing pet's information and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.Pet> UpdateAsync(Domain.Entities.Pet pet)
    {
        _context.Pets.Update(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    /// <summary>
    /// Permanently removes a pet from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet != null)
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Checks if a microchip number is already registered in the system.
    /// Can exclude a specific pet ID (useful when updating a pet's own microchip).
    /// </summary>
    public async Task<bool> MicrochipExistsAsync(string microchipNumber, Guid? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(microchipNumber))
        {
            return false;
        }

        var query = _context.Pets.AsNoTracking()
            .Where(p => p.MicrochipNumber == microchipNumber);

        // Exclude a specific ID if provided (for update scenarios)
        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
