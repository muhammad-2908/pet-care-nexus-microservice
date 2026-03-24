// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Examination entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Examination entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Examinations database table.
/// </summary>
public class ExaminationConfiguration : IEntityTypeConfiguration<Examination>
{
    /// <summary>
    /// Configures the Examination entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Examination> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Examinations");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Foreign Key Properties
        builder.Property(e => e.AppointmentId);

        builder.Property(e => e.PetId)
            .IsRequired();

        builder.Property(e => e.VeterinarianId)
            .IsRequired();

        // Date Properties
        builder.Property(e => e.ExaminationDate)
            .IsRequired();

        // String Properties - Optional fields
        builder.Property(e => e.ChiefComplaint)
            .HasMaxLength(500);

        builder.Property(e => e.ClinicalNotes)
            .HasMaxLength(5000);

        // Decimal Properties - Vital Signs
        builder.Property(e => e.Temperature)
            .HasPrecision(5, 2); // Format: 999.99

        builder.Property(e => e.Weight)
            .HasPrecision(6, 2); // Format: 9999.99

        // Integer Properties - Vital Signs
        builder.Property(e => e.HeartRate);

        builder.Property(e => e.RespiratoryRate);

        // Audit Properties (inherited from BaseEntity)
        builder.Property(e => e.CreatedDate)
            .IsRequired();

        builder.Property(e => e.UpdatedDate);

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(100);

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(100);

        // Relationships - One Examination has Many Diagnoses
        builder.HasMany(e => e.Diagnoses)
            .WithOne(d => d.Examination)
            .HasForeignKey(d => d.ExaminationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationships - One Examination has Many Prescriptions
        builder.HasMany(e => e.Prescriptions)
            .WithOne(p => p.Examination)
            .HasForeignKey(p => p.ExaminationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationships - One Examination has Many TreatmentPlans
        builder.HasMany(e => e.TreatmentPlans)
            .WithOne(t => t.Examination)
            .HasForeignKey(t => t.ExaminationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for better query performance
        builder.HasIndex(e => e.PetId);
        builder.HasIndex(e => e.VeterinarianId);
        builder.HasIndex(e => e.ExaminationDate);
        builder.HasIndex(e => e.AppointmentId);
    }
}
