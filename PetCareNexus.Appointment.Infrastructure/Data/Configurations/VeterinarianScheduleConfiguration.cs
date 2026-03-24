// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for VeterinarianSchedule entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Appointment.Domain.Entities;

namespace PetCareNexus.Appointment.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the VeterinarianSchedule entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the VeterinarianSchedules database table.
/// </summary>
public class VeterinarianScheduleConfiguration : IEntityTypeConfiguration<VeterinarianSchedule>
{
    /// <summary>
    /// Configures the VeterinarianSchedule entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<VeterinarianSchedule> builder)
    {
        // Specify the table name in the database
        builder.ToTable("VeterinarianSchedules");

        // Primary Key
        builder.HasKey(v => v.Id);

        // Foreign Key - Guid reference to Identity Service
        builder.Property(v => v.VeterinarianId)
            .IsRequired();

        // Day of Week - Integer from 0 (Sunday) to 6 (Saturday)
        builder.Property(v => v.DayOfWeek)
            .IsRequired();

        // Time Properties
        builder.Property(v => v.StartTime)
            .IsRequired();

        builder.Property(v => v.EndTime)
            .IsRequired();

        // Boolean Property
        builder.Property(v => v.IsAvailable)
            .IsRequired()
            .HasDefaultValue(true);

        // String Properties - Optional fields
        builder.Property(v => v.Notes)
            .HasMaxLength(2000);

        // Indexes for efficient querying
        builder.HasIndex(v => v.VeterinarianId)
            .HasDatabaseName("IX_VeterinarianSchedules_VeterinarianId");

        builder.HasIndex(v => v.DayOfWeek)
            .HasDatabaseName("IX_VeterinarianSchedules_DayOfWeek");

        builder.HasIndex(v => new { v.VeterinarianId, v.DayOfWeek })
            .HasDatabaseName("IX_VeterinarianSchedules_VeterinarianId_DayOfWeek");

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
