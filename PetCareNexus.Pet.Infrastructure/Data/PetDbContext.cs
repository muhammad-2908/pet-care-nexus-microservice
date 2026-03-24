// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Database context for the Pet Service
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Pet.Domain.Entities;
using PetCareNexus.Pet.Infrastructure.Data.Configurations;
using PetCareNexus.Shared.Common;

namespace PetCareNexus.Pet.Infrastructure.Data;

/// <summary>
/// Database context for the Pet Service.
/// This is the bridge between our C# code and the SQL database.
/// It manages all database operations for pets, allergies, and vaccinations in the system.
/// Think of it as a translator that converts our objects into database records and vice versa.
/// </summary>
public class PetDbContext : DbContext
{
    /// <summary>
    /// Creates a new instance of the Pet database context.
    /// The options parameter contains configuration like connection strings.
    /// </summary>
    /// <param name="options">Database configuration options</param>
    public PetDbContext(DbContextOptions<PetDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Collection of all pets in the system.
    /// Use this to query, add, update, or delete pet records.
    /// </summary>
    public DbSet<Domain.Entities.Pet> Pets => Set<Domain.Entities.Pet>();

    /// <summary>
    /// Collection of all pet allergies in the system.
    /// Use this to manage allergy information for pets.
    /// </summary>
    public DbSet<PetAllergy> PetAllergies => Set<PetAllergy>();

    /// <summary>
    /// Collection of all vaccinations in the system.
    /// Use this to track vaccination records for pets.
    /// </summary>
    public DbSet<Vaccination> Vaccinations => Set<Vaccination>();

    /// <summary>
    /// Configures how our entities are stored in the database.
    /// This method is called when the database is being set up.
    /// It applies all the configuration rules we've defined for each entity.
    /// </summary>
    /// <param name="modelBuilder">Tool for configuring database structure</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configuration for Pet entity
        modelBuilder.ApplyConfiguration(new PetConfiguration());

        // Apply configuration for PetAllergy entity
        modelBuilder.ApplyConfiguration(new PetAllergyConfiguration());

        // Apply configuration for Vaccination entity
        modelBuilder.ApplyConfiguration(new VaccinationConfiguration());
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
