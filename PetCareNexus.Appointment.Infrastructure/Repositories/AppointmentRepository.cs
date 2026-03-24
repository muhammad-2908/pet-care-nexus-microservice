// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Appointment entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Appointment.Infrastructure.Data;

namespace PetCareNexus.Appointment.Infrastructure.Repositories;

/// <summary>
/// Implementation of appointment data access operations.
/// This class handles all database interactions for appointments using Entity Framework Core.
/// Think of it as the data access layer that talks to SQL Server.
/// </summary>
public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppointmentDbContext _context;

    /// <summary>
    /// Creates a new instance of the appointment repository.
    /// The database context is injected by the dependency injection system.
    /// </summary>
    /// <param name="context">The database context for appointment operations</param>
    public AppointmentRepository(AppointmentDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a single appointment by its unique ID.
    /// </summary>
    public async Task<Domain.Entities.Appointment?> GetByIdAsync(Guid id)
    {
        return await _context.Appointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    /// <summary>
    /// Gets all appointments, optionally filtering by status.
    /// Results are sorted by appointment date and start time.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetAllAsync(string? status = null)
    {
        var query = _context.Appointments.AsNoTracking();

        // Filter by status if provided
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.Status == status);
        }

        // Sort by date and time
        return await query
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets appointments for a specific pet.
    /// Results are sorted by appointment date in descending order (most recent first).
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetByPetIdAsync(Guid petId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.PetId == petId)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets appointments for a specific owner.
    /// Results are sorted by appointment date in descending order.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetByOwnerIdAsync(Guid ownerId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.OwnerId == ownerId)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets appointments for a specific veterinarian.
    /// Results are sorted by appointment date and start time.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.VeterinarianId == veterinarianId)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets appointments for a specific date.
    /// Results are sorted by start time.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetByDateAsync(DateTime date)
    {
        var dateOnly = date.Date;
        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.AppointmentDate.Date == dateOnly)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Gets appointments within a date range.
    /// Results are sorted by appointment date and start time.
    /// </summary>
    public async Task<IEnumerable<Domain.Entities.Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var startDateOnly = startDate.Date;
        var endDateOnly = endDate.Date;

        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.AppointmentDate.Date >= startDateOnly && a.AppointmentDate.Date <= endDateOnly)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// Checks if a veterinarian has a scheduling conflict.
    /// Returns true if there's an overlapping appointment that isn't cancelled.
    /// </summary>
    public async Task<bool> HasConflictAsync(Guid veterinarianId, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, Guid? excludeAppointmentId = null)
    {
        var dateOnly = appointmentDate.Date;
        var query = _context.Appointments
            .AsNoTracking()
            .Where(a => a.VeterinarianId == veterinarianId &&
                       a.AppointmentDate.Date == dateOnly &&
                       a.Status != "Cancelled" && // Don't count cancelled appointments
                       ((a.StartTime < endTime && a.EndTime > startTime))); // Check for time overlap

        // Exclude a specific appointment if provided (for update scenarios)
        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        return await query.AnyAsync();
    }

    /// <summary>
    /// Adds a new appointment to the database and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.Appointment> AddAsync(Domain.Entities.Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    /// <summary>
    /// Updates an existing appointment's information and saves the changes.
    /// </summary>
    public async Task<Domain.Entities.Appointment> UpdateAsync(Domain.Entities.Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    /// <summary>
    /// Permanently removes an appointment from the database.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }
    }
}
