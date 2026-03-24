// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Prescription entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Prescription entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Prescriptions database table.
/// </summary>
public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    /// <summary>
    /// Configures the Prescription entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Prescriptions");

        // Primary Key
        builder.HasKey(p => p.Id);

        // Foreign Key Properties
        builder.Property(p => p.ExaminationId)
            .IsRequired();

        // String Properties - Required fields
        builder.Property(p => p.MedicationName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Dosage)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Frequency)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Duration)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Active");

        // String Properties - Optional fields
        builder.Property(p => p.Instructions)
            .HasMaxLength(2000);

        // Date Properties
        builder.Property(p => p.PrescribedDate)
            .IsRequired();

        builder.Property(p => p.ExpirationDate);

        // Integer Properties
        builder.Property(p => p.RefillsAllowed);

        // Audit Properties (inherited from BaseEntity)
        builder.Property(p => p.CreatedDate)
            .IsRequired();

        builder.Property(p => p.UpdatedDate);

        builder.Property(p => p.CreatedBy)
            .HasMaxLength(100);

        builder.Property(p => p.UpdatedBy)
            .HasMaxLength(100);

        // Indexes for better query performance
        builder.HasIndex(p => p.ExaminationId);
        builder.HasIndex(p => p.MedicationName);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.PrescribedDate);
    }
}
