// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Pet entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetCareNexus.Pet.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Pet entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Pets database table.
/// </summary>
public class PetConfiguration : IEntityTypeConfiguration<Domain.Entities.Pet>
{
    /// <summary>
    /// Configures the Pet entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Domain.Entities.Pet> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Pets");

        // Primary Key
        builder.HasKey(p => p.Id);

        // String Properties - Required fields
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Species)
            .IsRequired()
            .HasMaxLength(50);

        // String Properties - Optional fields
        builder.Property(p => p.Breed)
            .HasMaxLength(100);

        builder.Property(p => p.Gender)
            .HasMaxLength(20);

        builder.Property(p => p.Color)
            .HasMaxLength(50);

        builder.Property(p => p.MicrochipNumber)
            .HasMaxLength(50);

        // Create index on MicrochipNumber for faster lookups
        builder.HasIndex(p => p.MicrochipNumber);

        builder.Property(p => p.Notes)
            .HasMaxLength(2000);

        // Decimal property for weight
        builder.Property(p => p.Weight)
            .HasPrecision(10, 2);

        // Date properties
        builder.Property(p => p.DateOfBirth);

        // Boolean property
        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Guid property for OwnerId (foreign reference to PetOwner service)
        builder.Property(p => p.OwnerId)
            .IsRequired();

        // Create index on OwnerId for faster queries
        builder.HasIndex(p => p.OwnerId);

        // Computed Property - Don't store AgeInYears in database, it's calculated
        builder.Ignore(p => p.AgeInYears);

        // Relationships
        // One Pet has many Allergies
        builder.HasMany(p => p.Allergies)
            .WithOne(a => a.Pet)
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // One Pet has many Vaccinations
        builder.HasMany(p => p.Vaccinations)
            .WithOne(v => v.Pet)
            .HasForeignKey(v => v.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Audit Properties (inherited from BaseEntity)
        builder.Property(p => p.CreatedDate)
            .IsRequired();

        builder.Property(p => p.UpdatedDate);

        builder.Property(p => p.CreatedBy)
            .HasMaxLength(100);

        builder.Property(p => p.UpdatedBy)
            .HasMaxLength(100);
    }
}
