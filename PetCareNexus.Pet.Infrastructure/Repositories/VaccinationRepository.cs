// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Vaccination entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Pet.Domain.Entities;
using PetCareNexus.Pet.Infrastructure.Data;

namespace PetCareNexus.Pet.Infrastructure.Repositories;

/// <summary>
/// Implementation of vaccination data access operations.
/// This class handles all database interactions for vaccinations using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class VaccinationRepository : IVaccinationRepository
{
    private readonly PetDbContext _context;

    /// <summary>
    /// Creates a new instance of the vaccination repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for vaccination operations</param>
    public VaccinationRepository(PetDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single vaccination record by its unique ID.
    /// </summary>
    public async Task<Vaccination?> GetByIdAsync(Guid id)
    {
        return await _context.Vaccinations
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    /// <summary>
    /// Gets all vaccination records in the system.
    /// Results are sorted by date administered (most recent first).
    /// </summary>
    public async Task<IEnumerable<Vaccination>> GetAllAsync()
    {
        return await _context.Vaccinations
            .AsNoTracking()
            .OrderByDescending(v => v.DateAdministered)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all vaccination records for a specific pet.
    /// Results are sorted by date administered (most recent first).
    /// </summary>
    public async Task<IEnumerable<Vaccination>> GetByPetIdAsync(Guid petId)
    {
        return await _context.Vaccinations
            .AsNoTracking()
            .Where(v => v.PetId == petId)
            .OrderByDescending(v => v.DateAdministered)
            .ToListAsync();
    }

    /// <summary>
    /// Gets vaccinations that are due or overdue as of a specific date.
    /// Defaults to today's date if not specified.
    /// Results are sorted by due date (most overdue first).
    /// </summary>
    public async Task<IEnumerable<Vaccination>> GetDueVaccinationsAsync(DateTime? asOfDate = null)
    {
        var checkDate = asOfDate ?? DateTime.Today;

        return await _context.Vaccinations
            .AsNoTracking()
            .Where(v => v.NextDueDate.HasValue && v.NextDueDate.Value <= checkDate)
            .OrderBy(v => v.NextDueDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets vaccinations administered by a specific veterinarian.
    /// Results are sorted by date administered (most recent first).
    /// </summary>
    public async Task<IEnumerable<Vaccination>> GetByVeterinarianAsync(Guid veterinarianId)
    {
        return await _context.Vaccinations
            .AsNoTracking()
            .Where(v => v.VeterinarianId == veterinarianId)
            .OrderByDescending(v => v.DateAdministered)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new vaccination record to the database and saves the changes.
    /// </summary>
    public async Task<Vaccination> AddAsync(Vaccination vaccination)
    {
        await _context.Vaccinations.AddAsync(vaccination);
        await _context.SaveChangesAsync();
        return vaccination;
    }

    /// <summary>
    /// Updates an existing vaccination record's information and saves the changes.
    /// </summary>
    public async Task<Vaccination> UpdateAsync(Vaccination vaccination)
    {
        _context.Vaccinations.Update(vaccination);
        await _context.SaveChangesAsync();
        return vaccination;
    }

    /// <summary>
    /// Permanently removes a vaccination record from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var vaccination = await _context.Vaccinations.FindAsync(id);
        if (vaccination != null)
        {
            _context.Vaccinations.Remove(vaccination);
            await _context.SaveChangesAsync();
        }
    }
}
