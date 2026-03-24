// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Database context for the Identity Service
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Identity.Domain.Entities;
using PetCareNexus.Identity.Infrastructure.Data.Configurations;

namespace PetCareNexus.Identity.Infrastructure.Data;

/// <summary>
/// Database context for the Identity Service.
/// This is the bridge between our C# code and the SQL database.
/// It manages all database operations for users, roles, and user-role assignments.
/// Think of it as a translator that converts our objects into database records and vice versa.
/// </summary>
public class IdentityDbContext : DbContext
{
    /// <summary>
    /// Creates a new instance of the Identity database context.
    /// The options parameter contains configuration like connection strings.
    /// </summary>
    /// <param name="options">Database configuration options</param>
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Collection of all users in the system.
    /// Use this to query, add, update, or delete user records.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Collection of all roles in the system.
    /// Roles define what users can do (Admin, Veterinarian, Receptionist, etc.)
    /// </summary>
    public DbSet<Role> Roles => Set<Role>();

    /// <summary>
    /// Collection of user-role assignments.
    /// This links users to their roles (a user can have multiple roles).
    /// </summary>
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    /// <summary>
    /// Configures how our entities are stored in the database.
    /// This method is called when the database is being set up.
    /// It applies all the configuration rules we've defined for each entity.
    /// </summary>
    /// <param name="modelBuilder">Tool for configuring database structure</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configuration for each entity type
        // These configurations define things like column names, required fields, indexes, etc.
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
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
            if (entry.Entity is PetCareNexus.Shared.Common.BaseEntity entity)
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
