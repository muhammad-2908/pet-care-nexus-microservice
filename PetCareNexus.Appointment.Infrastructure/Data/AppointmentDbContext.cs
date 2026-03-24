// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Database context for the Appointment Service
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Appointment.Domain.Entities;
using PetCareNexus.Appointment.Infrastructure.Data.Configurations;
using PetCareNexus.Shared.Common;

namespace PetCareNexus.Appointment.Infrastructure.Data;

/// <summary>
/// Database context for the Appointment Service.
/// This is the bridge between our C# code and the SQL database.
/// It manages all database operations for appointments and veterinarian schedules in the system.
/// Think of it as a translator that converts our objects into database records and vice versa.
/// </summary>
public class AppointmentDbContext : DbContext
{
    /// <summary>
    /// Creates a new instance of the Appointment database context.
    /// The options parameter contains configuration like connection strings.
    /// </summary>
    /// <param name="options">Database configuration options</param>
    public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Collection of all appointments in the system.
    /// Use this to query, add, update, or delete appointment records.
    /// </summary>
    public DbSet<Domain.Entities.Appointment> Appointments => Set<Domain.Entities.Appointment>();

    /// <summary>
    /// Collection of all veterinarian schedules in the system.
    /// Use this to query, add, update, or delete veterinarian schedule records.
    /// </summary>
    public DbSet<VeterinarianSchedule> VeterinarianSchedules => Set<VeterinarianSchedule>();

    /// <summary>
    /// Configures how our entities are stored in the database.
    /// This method is called when the database is being set up.
    /// It applies all the configuration rules we've defined for each entity.
    /// </summary>
    /// <param name="modelBuilder">Tool for configuring database structure</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configuration for Appointment entity
        // This configuration defines things like column names, required fields, indexes, etc.
        modelBuilder.ApplyConfiguration(new AppointmentConfiguration());

        // Apply configuration for VeterinarianSchedule entity
        modelBuilder.ApplyConfiguration(new VeterinarianScheduleConfiguration());
    }

    /// <summary>
    /// Automatically sets audit fields (CreatedDate, UpdatedDate) before saving.
    /// This ensures we always track when records were created or modified.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Find all entities that are being added or modified
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            // Set UpdatedDate for all changes
            if (entry.Entity is BaseEntity entity)
            {
                if (entry.State == EntityState.Added)
                {
                    // New record - set creation date
                    entity.CreatedDate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    // Existing record being updated - set update date
                    entity.UpdatedDate = DateTime.UtcNow;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
