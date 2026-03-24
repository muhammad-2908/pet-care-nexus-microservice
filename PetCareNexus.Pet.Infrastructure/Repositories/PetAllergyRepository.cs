// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for PetAllergy entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Pet.Domain.Entities;
using PetCareNexus.Pet.Infrastructure.Data;

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Implementation of pet allergy data access operations.
/// This class handles all database interactions for pet allergies using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class PetAllergyRepository : IPetAllergyRepository
{
    private readonly PetDbContext _context;

    /// <summary>
    /// Creates a new instance of the pet allergy repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for pet allergy operations</param>
    public PetAllergyRepository(PetDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single pet allergy by its unique ID.
    /// </summary>
    public async Task<PetAllergy?> GetByIdAsync(Guid id)
    {
        return await _context.PetAllergies
            .AsNoTracking()
            .FirstOrDefaultAsync(pa => pa.Id == id);
    }

    /// <summary>
    /// Gets all pet allergies in the system.
    /// Results are sorted by allergy type for easy browsing.
    /// </summary>
    public async Task<IEnumerable<PetAllergy>> GetAllAsync()
    {
        return await _context.PetAllergies
            .AsNoTracking()
            .OrderBy(pa => pa.AllergyType)
            .ThenBy(pa => pa.Description)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all allergies for a specific pet.
    /// Results are sorted by severity (most severe first) then by type.
    /// </summary>
    public async Task<IEnumerable<PetAllergy>> GetByPetIdAsync(Guid petId)
    {
        return await _context.PetAllergies
            .AsNoTracking()
            .Where(pa => pa.PetId == petId)
            .OrderByDescending(pa => pa.Severity)
            .ThenBy(pa => pa.AllergyType)
            .ToListAsync();
    }

    /// <summary>
    /// Gets allergies by severity level.
    /// Useful for identifying pets with severe allergies that need extra care.
    /// </summary>
    public async Task<IEnumerable<PetAllergy>> GetBySeverityAsync(string severity)
    {
        return await _context.PetAllergies
            .AsNoTracking()
            .Where(pa => pa.Severity != null && pa.Severity.ToLower() == severity.ToLower())
            .OrderBy(pa => pa.AllergyType)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new pet allergy to the database and saves the changes.
    /// </summary>
    public async Task<PetAllergy> AddAsync(PetAllergy allergy)
    {
        await _context.PetAllergies.AddAsync(allergy);
        await _context.SaveChangesAsync();
        return allergy;
    }

    /// <summary>
    /// Updates an existing pet allergy's information and saves the changes.
    /// </summary>
    public async Task<PetAllergy> UpdateAsync(PetAllergy allergy)
    {
        _context.PetAllergies.Update(allergy);
        await _context.SaveChangesAsync();
        return allergy;
    }

    /// <summary>
    /// Permanently removes a pet allergy from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var allergy = await _context.PetAllergies.FindAsync(id);
        if (allergy != null)
        {
            _context.PetAllergies.Remove(allergy);
            await _context.SaveChangesAsync();
        }
    }
}
