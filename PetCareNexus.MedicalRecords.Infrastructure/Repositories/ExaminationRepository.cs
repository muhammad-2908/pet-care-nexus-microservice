// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Examination entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Data;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Implementation of examination data access operations.
/// This class handles all database interactions for examinations using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class ExaminationRepository : IExaminationRepository
{
    private readonly MedicalRecordsDbContext _context;

    /// <summary>
    /// Creates a new instance of the examination repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for medical records operations</param>
    public ExaminationRepository(MedicalRecordsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single examination by ID with all related data.
    /// </summary>
    public async Task<Examination?> GetByIdAsync(Guid id)
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <summary>
    /// Gets all examinations, sorted by most recent first.
    /// </summary>
    public async Task<IEnumerable<Examination>> GetAllAsync()
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .OrderByDescending(e => e.ExaminationDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all examinations for a specific pet, sorted by most recent first.
    /// </summary>
    public async Task<IEnumerable<Examination>> GetByPetIdAsync(Guid petId)
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .Where(e => e.PetId == petId)
            .OrderByDescending(e => e.ExaminationDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all examinations performed by a specific veterinarian.
    /// </summary>
    public async Task<IEnumerable<Examination>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .Where(e => e.VeterinarianId == veterinarianId)
            .OrderByDescending(e => e.ExaminationDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets the examination for a specific appointment.
    /// </summary>
    public async Task<Examination?> GetByAppointmentIdAsync(Guid appointmentId)
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.AppointmentId == appointmentId);
    }

    /// <summary>
    /// Gets examinations within a specific date range.
    /// </summary>
    public async Task<IEnumerable<Examination>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Examinations
            .Include(e => e.Diagnoses)
            .Include(e => e.Prescriptions)
            .Include(e => e.TreatmentPlans)
            .AsNoTracking()
            .Where(e => e.ExaminationDate >= startDate && e.ExaminationDate <= endDate)
            .OrderByDescending(e => e.ExaminationDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new examination to the database and saves the changes.
    /// </summary>
    public async Task<Examination> AddAsync(Examination examination)
    {
        await _context.Examinations.AddAsync(examination);
        await _context.SaveChangesAsync();
        return examination;
    }

    /// <summary>
    /// Updates an existing examination's information and saves the changes.
    /// </summary>
    public async Task<Examination> UpdateAsync(Examination examination)
    {
        _context.Examinations.Update(examination);
        await _context.SaveChangesAsync();
        return examination;
    }

    /// <summary>
    /// Permanently removes an examination from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var examination = await _context.Examinations.FindAsync(id);
        if (examination != null)
        {
            _context.Examinations.Remove(examination);
            await _context.SaveChangesAsync();
        }
    }
}
