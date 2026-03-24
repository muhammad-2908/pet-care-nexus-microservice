// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for PetAllergy entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Pet.Domain.Entities;

namespace PetCareNexus.Pet.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the PetAllergy entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the PetAllergies database table.
/// </summary>
public class PetAllergyConfiguration : IEntityTypeConfiguration<PetAllergy>
{
    /// <summary>
    /// Configures the PetAllergy entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<PetAllergy> builder)
    {
        // Specify the table name in the database
        builder.ToTable("PetAllergies");

        // Primary Key
        builder.HasKey(pa => pa.Id);

        // Foreign Key - Required
        builder.Property(pa => pa.PetId)
            .IsRequired();

        // String Properties - Required fields
        builder.Property(pa => pa.AllergyType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(pa => pa.Description)
            .IsRequired()
            .HasMaxLength(500);

        // String Properties - Optional fields
        builder.Property(pa => pa.Severity)
            .HasMaxLength(50);

        // Create index on PetId for faster queries
        builder.HasIndex(pa => pa.PetId);

        // Relationship already configured in PetConfiguration
        // This is the "many" side of the One-to-Many relationship

        // Audit Properties (inherited from BaseEntity)
        builder.Property(pa => pa.CreatedDate)
            .IsRequired();

        builder.Property(pa => pa.UpdatedDate);

        builder.Property(pa => pa.CreatedBy)
            .HasMaxLength(100);

        builder.Property(pa => pa.UpdatedBy)
            .HasMaxLength(100);
    }
}
