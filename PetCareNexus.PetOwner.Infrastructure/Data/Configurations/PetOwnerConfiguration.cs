// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for PetOwner entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetCareNexus.PetOwner.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the PetOwner entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the PetOwners database table.
/// </summary>
public class PetOwnerConfiguration : IEntityTypeConfiguration<Domain.Entities.PetOwner>
{
    /// <summary>
    /// Configures the PetOwner entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Domain.Entities.PetOwner> builder)
    {
        // Specify the table name in the database
        builder.ToTable("PetOwners");

        // Primary Key
        builder.HasKey(p => p.Id);

        // String Properties - Required fields
        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(256);

        // Email must be unique - prevents duplicate email addresses
        builder.HasIndex(p => p.Email)
            .IsUnique();

        builder.Property(p => p.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        // String Properties - Optional fields
        builder.Property(p => p.AlternatePhone)
            .HasMaxLength(20);

        builder.Property(p => p.Address)
            .HasMaxLength(500);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.State)
            .HasMaxLength(50);

        builder.Property(p => p.ZipCode)
            .HasMaxLength(10);

        builder.Property(p => p.PreferredContactMethod)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Email");

        builder.Property(p => p.Notes)
            .HasMaxLength(2000);

        // Boolean property
        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Computed Property - Don't store FullName in database, it's calculated
        builder.Ignore(p => p.FullName);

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
