// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Diagnosis entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Diagnosis entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Diagnoses database table.
/// </summary>
public class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
{
    /// <summary>
    /// Configures the Diagnosis entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Diagnosis> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Diagnoses");

        // Primary Key
        builder.HasKey(d => d.Id);

        // Foreign Key Properties
        builder.Property(d => d.ExaminationId)
            .IsRequired();

        // String Properties - Optional fields
        builder.Property(d => d.DiagnosisCode)
            .HasMaxLength(50);

        // String Properties - Required fields
        builder.Property(d => d.DiagnosisDescription)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(d => d.Severity)
            .HasMaxLength(50);

        builder.Property(d => d.Notes)
            .HasMaxLength(2000);

        // Audit Properties (inherited from BaseEntity)
        builder.Property(d => d.CreatedDate)
            .IsRequired();

        builder.Property(d => d.UpdatedDate);

        builder.Property(d => d.CreatedBy)
            .HasMaxLength(100);

        builder.Property(d => d.UpdatedBy)
            .HasMaxLength(100);

        // Indexes for better query performance
        builder.HasIndex(d => d.ExaminationId);
        builder.HasIndex(d => d.DiagnosisCode);
    }
}
