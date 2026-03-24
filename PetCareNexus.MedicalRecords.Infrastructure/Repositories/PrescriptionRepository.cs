// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Prescription entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Data;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Implementation of prescription data access operations.
/// This class handles all database interactions for prescriptions using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly MedicalRecordsDbContext _context;

    /// <summary>
    /// Creates a new instance of the prescription repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for medical records operations</param>
    public PrescriptionRepository(MedicalRecordsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single prescription by its unique ID.
    /// </summary>
    public async Task<Prescription?> GetByIdAsync(Guid id)
    {
        return await _context.Prescriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Gets all prescriptions in the system.
    /// </summary>
    public async Task<IEnumerable<Prescription>> GetAllAsync()
    {
        return await _context.Prescriptions
            .AsNoTracking()
            .OrderByDescending(p => p.PrescribedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all prescriptions for a specific examination.
    /// </summary>
    public async Task<IEnumerable<Prescription>> GetByExaminationIdAsync(Guid examinationId)
    {
        return await _context.Prescriptions
            .AsNoTracking()
            .Where(p => p.ExaminationId == examinationId)
            .OrderBy(p => p.MedicationName)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all prescriptions with a specific status.
    /// </summary>
    public async Task<IEnumerable<Prescription>> GetByStatusAsync(string status)
    {
        return await _context.Prescriptions
            .AsNoTracking()
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.PrescribedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets prescriptions expiring within a specific date range.
    /// </summary>
    public async Task<IEnumerable<Prescription>> GetExpiringInRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Prescriptions
            .AsNoTracking()
            .Where(p => p.ExpirationDate.HasValue &&
                       p.ExpirationDate >= startDate &&
                       p.ExpirationDate <= endDate)
            .OrderBy(p => p.ExpirationDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new prescription to the database and saves the changes.
    /// </summary>
    public async Task<Prescription> AddAsync(Prescription prescription)
    {
        await _context.Prescriptions.AddAsync(prescription);
        await _context.SaveChangesAsync();
        return prescription;
    }

    /// <summary>
    /// Updates an existing prescription's information and saves the changes.
    /// </summary>
    public async Task<Prescription> UpdateAsync(Prescription prescription)
    {
        _context.Prescriptions.Update(prescription);
        await _context.SaveChangesAsync();
        return prescription;
    }

    /// <summary>
    /// Permanently removes a prescription from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var prescription = await _context.Prescriptions.FindAsync(id);
        if (prescription != null)
        {
            _context.Prescriptions.Remove(prescription);
            await _context.SaveChangesAsync();
        }
    }
}
