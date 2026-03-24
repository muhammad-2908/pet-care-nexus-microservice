// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for TreatmentPlan entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the TreatmentPlan entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the TreatmentPlans database table.
/// </summary>
public class TreatmentPlanConfiguration : IEntityTypeConfiguration<TreatmentPlan>
{
    /// <summary>
    /// Configures the TreatmentPlan entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<TreatmentPlan> builder)
    {
        // Specify the table name in the database
        builder.ToTable("TreatmentPlans");

        // Primary Key
        builder.HasKey(t => t.Id);

        // Foreign Key Properties
        builder.Property(t => t.ExaminationId)
            .IsRequired();

        // String Properties - Required fields
        builder.Property(t => t.TreatmentDescription)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Active");

        // String Properties - Optional fields
        builder.Property(t => t.ProgressNotes)
            .HasMaxLength(5000);

        // Date Properties
        builder.Property(t => t.StartDate);

        builder.Property(t => t.EndDate);

        builder.Property(t => t.NextReviewDate);

        // Audit Properties (inherited from BaseEntity)
        builder.Property(t => t.CreatedDate)
            .IsRequired();

        builder.Property(t => t.UpdatedDate);

        builder.Property(t => t.CreatedBy)
            .HasMaxLength(100);

        builder.Property(t => t.UpdatedBy)
            .HasMaxLength(100);

        // Indexes for better query performance
        builder.HasIndex(t => t.ExaminationId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.StartDate);
        builder.HasIndex(t => t.NextReviewDate);
    }
}
