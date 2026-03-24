// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Vaccination entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Pet.Domain.Entities;

namespace PetCareNexus.Pet.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Vaccination entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Vaccinations database table.
/// </summary>
public class VaccinationConfiguration : IEntityTypeConfiguration<Vaccination>
{
    /// <summary>
    /// Configures the Vaccination entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Vaccination> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Vaccinations");

        // Primary Key
        builder.HasKey(v => v.Id);

        // Foreign Key - Required
        builder.Property(v => v.PetId)
            .IsRequired();

        // String Properties - Required fields
        builder.Property(v => v.VaccineName)
            .IsRequired()
            .HasMaxLength(100);

        // Date Properties - Required
        builder.Property(v => v.DateAdministered)
            .IsRequired();

        // Date Properties - Optional
        builder.Property(v => v.NextDueDate);

        // Guid Properties - Optional (reference to veterinarian in another service)
        builder.Property(v => v.VeterinarianId);

        // String Properties - Optional fields
        builder.Property(v => v.Notes)
            .HasMaxLength(1000);

        // Create index on PetId for faster queries
        builder.HasIndex(v => v.PetId);

        // Create index on DateAdministered for filtering by date
        builder.HasIndex(v => v.DateAdministered);

        // Create index on NextDueDate for finding upcoming vaccinations
        builder.HasIndex(v => v.NextDueDate);

        // Relationship already configured in PetConfiguration
        // This is the "many" side of the One-to-Many relationship

        // Audit Properties (inherited from BaseEntity)
        builder.Property(v => v.CreatedDate)
            .IsRequired();

        builder.Property(v => v.UpdatedDate);

        builder.Property(v => v.CreatedBy)
            .HasMaxLength(100);

        builder.Property(v => v.UpdatedBy)
            .HasMaxLength(100);
    }
}
