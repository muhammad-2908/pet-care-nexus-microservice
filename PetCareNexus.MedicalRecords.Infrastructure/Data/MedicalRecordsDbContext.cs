// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Database context for the MedicalRecords Service
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Data.Configurations;
using PetCareNexus.Shared.Common;

namespace PetCareNexus.MedicalRecords.Infrastructure.Data;

/// <summary>
/// Database context for the MedicalRecords Service.
/// This is the bridge between our C# code and the SQL database.
/// It manages all database operations for medical records including examinations, diagnoses, prescriptions, and treatment plans.
/// Think of it as a translator that converts our objects into database records and vice versa.
/// </summary>
public class MedicalRecordsDbContext : DbContext
{
    /// <summary>
    /// Creates a new instance of the MedicalRecords database context.
    /// The options parameter contains configuration like connection strings.
    /// </summary>
    /// <param name="options">Database configuration options</param>
    public MedicalRecordsDbContext(DbContextOptions<MedicalRecordsDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Collection of all examinations in the system.
    /// Use this to query, add, update, or delete examination records.
    /// </summary>
    public DbSet<Examination> Examinations => Set<Examination>();

    /// <summary>
    /// Collection of all diagnoses in the system.
    /// Use this to query, add, update, or delete diagnosis records.
    /// </summary>
    public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();

    /// <summary>
    /// Collection of all prescriptions in the system.
    /// Use this to query, add, update, or delete prescription records.
    /// </summary>
    public DbSet<Prescription> Prescriptions => Set<Prescription>();

    /// <summary>
    /// Collection of all treatment plans in the system.
    /// Use this to query, add, update, or delete treatment plan records.
    /// </summary>
    public DbSet<TreatmentPlan> TreatmentPlans => Set<TreatmentPlan>();

    /// <summary>
    /// Configures how our entities are stored in the database.
    /// This method is called when the database is being set up.
    /// It applies all the configuration rules we've defined for each entity.
    /// </summary>
    /// <param name="modelBuilder">Tool for configuring database structure</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations for all entities
        modelBuilder.ApplyConfiguration(new ExaminationConfiguration());
        modelBuilder.ApplyConfiguration(new DiagnosisConfiguration());
        modelBuilder.ApplyConfiguration(new PrescriptionConfiguration());
        modelBuilder.ApplyConfiguration(new TreatmentPlanConfiguration());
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
