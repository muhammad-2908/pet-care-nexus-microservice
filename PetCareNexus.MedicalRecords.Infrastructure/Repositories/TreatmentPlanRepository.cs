// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for TreatmentPlan entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Data;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Implementation of treatment plan data access operations.
/// This class handles all database interactions for treatment plans using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class TreatmentPlanRepository : ITreatmentPlanRepository
{
    private readonly MedicalRecordsDbContext _context;

    /// <summary>
    /// Creates a new instance of the treatment plan repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for medical records operations</param>
    public TreatmentPlanRepository(MedicalRecordsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single treatment plan by its unique ID.
    /// </summary>
    public async Task<TreatmentPlan?> GetByIdAsync(Guid id)
    {
        return await _context.TreatmentPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>
    /// Gets all treatment plans in the system.
    /// </summary>
    public async Task<IEnumerable<TreatmentPlan>> GetAllAsync()
    {
        return await _context.TreatmentPlans
            .AsNoTracking()
            .OrderByDescending(t => t.StartDate ?? t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all treatment plans for a specific examination.
    /// </summary>
    public async Task<IEnumerable<TreatmentPlan>> GetByExaminationIdAsync(Guid examinationId)
    {
        return await _context.TreatmentPlans
            .AsNoTracking()
            .Where(t => t.ExaminationId == examinationId)
            .OrderBy(t => t.StartDate ?? t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all treatment plans with a specific status.
    /// </summary>
    public async Task<IEnumerable<TreatmentPlan>> GetByStatusAsync(string status)
    {
        return await _context.TreatmentPlans
            .AsNoTracking()
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.StartDate ?? t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets treatment plans that need review within a specific date range.
    /// </summary>
    public async Task<IEnumerable<TreatmentPlan>> GetNeedingReviewInRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.TreatmentPlans
            .AsNoTracking()
            .Where(t => t.NextReviewDate.HasValue &&
                       t.NextReviewDate >= startDate &&
                       t.NextReviewDate <= endDate)
            .OrderBy(t => t.NextReviewDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new treatment plan to the database and saves the changes.
    /// </summary>
    public async Task<TreatmentPlan> AddAsync(TreatmentPlan treatmentPlan)
    {
        await _context.TreatmentPlans.AddAsync(treatmentPlan);
        await _context.SaveChangesAsync();
        return treatmentPlan;
    }

    /// <summary>
    /// Updates an existing treatment plan's information and saves the changes.
    /// </summary>
    public async Task<TreatmentPlan> UpdateAsync(TreatmentPlan treatmentPlan)
    {
        _context.TreatmentPlans.Update(treatmentPlan);
        await _context.SaveChangesAsync();
        return treatmentPlan;
    }

    /// <summary>
    /// Permanently removes a treatment plan from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var treatmentPlan = await _context.TreatmentPlans.FindAsync(id);
        if (treatmentPlan != null)
        {
            _context.TreatmentPlans.Remove(treatmentPlan);
            await _context.SaveChangesAsync();
        }
    }
}
