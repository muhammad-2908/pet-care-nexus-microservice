// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for VeterinarianSchedule entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Appointment.Domain.Entities;
using PetCareNexus.Appointment.Infrastructure.Data;

namespace PetCareNexus.Appointment.Infrastructure.Repositories;

/// <summary>
/// Implementation of veterinarian schedule data access operations.
/// This class handles all database interactions for veterinarian schedules using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class VeterinarianScheduleRepository : IVeterinarianScheduleRepository
{
    private readonly AppointmentDbContext _context;

    /// <summary>
    /// Creates a new instance of the veterinarian schedule repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for schedule operations</param>
    public VeterinarianScheduleRepository(AppointmentDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single veterinarian schedule by its unique ID.
    /// </summary>
    public async Task<VeterinarianSchedule?> GetByIdAsync(Guid id)
    {
        return await _context.VeterinarianSchedules
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    /// <summary>
    /// Gets all veterinarian schedules, optionally filtering to only available ones.
    /// Results are sorted by veterinarian ID and then day of week.
    /// </summary>
    public async Task<IEnumerable<VeterinarianSchedule>> GetAllAsync(bool availableOnly = false)
    {
        var query = _context.VeterinarianSchedules.AsNoTracking();

        // Filter to available schedules only if requested
        if (availableOnly)
        {
            query = query.Where(v => v.IsAvailable);
        }

        // Sort by veterinarian, then day of week
        return await query
            .OrderBy(v => v.VeterinarianId)
            .ThenBy(v => v.DayOfWeek)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all schedules for a specific veterinarian.
    /// Results are sorted by day of week.
    /// </summary>
    public async Task<IEnumerable<VeterinarianSchedule>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        return await _context.VeterinarianSchedules
            .AsNoTracking()
            .Where(v => v.VeterinarianId == veterinarianId)
            .OrderBy(v => v.DayOfWeek)
            .ToListAsync();
    }

    /// <summary>
    /// Gets schedules for a specific day of the week.
    /// Results are sorted by start time.
    /// </summary>
    public async Task<IEnumerable<VeterinarianSchedule>> GetByDayOfWeekAsync(int dayOfWeek)
    {
        return await _context.VeterinarianSchedules
            .AsNoTracking()
            .Where(v => v.DayOfWeek == dayOfWeek && v.IsAvailable)
            .OrderBy(v => v.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets the schedule for a specific veterinarian on a specific day.
    /// </summary>
    public async Task<VeterinarianSchedule?> GetByVeterinarianAndDayAsync(Guid veterinarianId, int dayOfWeek)
    {
        return await _context.VeterinarianSchedules
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VeterinarianId == veterinarianId && v.DayOfWeek == dayOfWeek);
    }

    /// <summary>
    /// Checks if a schedule already exists for a veterinarian on a specific day.
    /// Can exclude a specific schedule ID (useful when updating a schedule).
    /// </summary>
    public async Task<bool> ExistsAsync(Guid veterinarianId, int dayOfWeek, Guid? excludeId = null)
    {
        var query = _context.VeterinarianSchedules.AsNoTracking()
            .Where(v => v.VeterinarianId == veterinarianId && v.DayOfWeek == dayOfWeek);

        // Exclude a specific ID if provided (for update scenarios)
        if (excludeId.HasValue)
        {
            query = query.Where(v => v.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    /// <summary>
    /// Adds a new veterinarian schedule to the database and saves the changes.
    /// </summary>
    public async Task<VeterinarianSchedule> AddAsync(VeterinarianSchedule schedule)
    {
        await _context.VeterinarianSchedules.AddAsync(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    /// <summary>
    /// Updates an existing veterinarian schedule's information and saves the changes.
    /// </summary>
    public async Task<VeterinarianSchedule> UpdateAsync(VeterinarianSchedule schedule)
    {
        _context.VeterinarianSchedules.Update(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    /// <summary>
    /// Permanently removes a veterinarian schedule from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var schedule = await _context.VeterinarianSchedules.FindAsync(id);
        if (schedule != null)
        {
            _context.VeterinarianSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    }
}
