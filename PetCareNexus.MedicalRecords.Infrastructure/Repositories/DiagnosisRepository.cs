// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Diagnosis entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Data;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Implementation of diagnosis data access operations.
/// This class handles all database interactions for diagnoses using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class DiagnosisRepository : IDiagnosisRepository
{
    private readonly MedicalRecordsDbContext _context;

    /// <summary>
    /// Creates a new instance of the diagnosis repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for medical records operations</param>
    public DiagnosisRepository(MedicalRecordsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single diagnosis by its unique ID.
    /// </summary>
    public async Task<Diagnosis?> GetByIdAsync(Guid id)
    {
        return await _context.Diagnoses
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    /// <summary>
    /// Gets all diagnoses in the system.
    /// </summary>
    public async Task<IEnumerable<Diagnosis>> GetAllAsync()
    {
        return await _context.Diagnoses
            .AsNoTracking()
            .OrderByDescending(d => d.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all diagnoses for a specific examination.
    /// </summary>
    public async Task<IEnumerable<Diagnosis>> GetByExaminationIdAsync(Guid examinationId)
    {
        return await _context.Diagnoses
            .AsNoTracking()
            .Where(d => d.ExaminationId == examinationId)
            .OrderBy(d => d.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all diagnoses with a specific diagnosis code.
    /// </summary>
    public async Task<IEnumerable<Diagnosis>> GetByDiagnosisCodeAsync(string code)
    {
        return await _context.Diagnoses
            .AsNoTracking()
            .Where(d => d.DiagnosisCode == code)
            .OrderByDescending(d => d.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new diagnosis to the database and saves the changes.
    /// </summary>
    public async Task<Diagnosis> AddAsync(Diagnosis diagnosis)
    {
        await _context.Diagnoses.AddAsync(diagnosis);
        await _context.SaveChangesAsync();
        return diagnosis;
    }

    /// <summary>
    /// Updates an existing diagnosis's information and saves the changes.
    /// </summary>
    public async Task<Diagnosis> UpdateAsync(Diagnosis diagnosis)
    {
        _context.Diagnoses.Update(diagnosis);
        await _context.SaveChangesAsync();
        return diagnosis;
    }

    /// <summary>
    /// Permanently removes a diagnosis from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var diagnosis = await _context.Diagnoses.FindAsync(id);
        if (diagnosis != null)
        {
            _context.Diagnoses.Remove(diagnosis);
            await _context.SaveChangesAsync();
        }
    }
}
