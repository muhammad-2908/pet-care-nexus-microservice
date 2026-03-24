// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Appointment entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetCareNexus.Appointment.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Appointment entity is stored in the database.
/// This class defines table structure, column properties, indexes, and relationships.
/// Think of it as the blueprint for the Appointments database table.
/// </summary>
public class AppointmentConfiguration : IEntityTypeConfiguration<Domain.Entities.Appointment>
{
    /// <summary>
    /// Configures the Appointment entity for the database.
    /// Sets up column types, constraints, indexes, and other database-specific settings.
    /// </summary>
    /// <param name="builder">The tool used to configure the entity</param>
    public void Configure(EntityTypeBuilder<Domain.Entities.Appointment> builder)
    {
        // Specify the table name in the database
        builder.ToTable("Appointments");

        // Primary Key
        builder.HasKey(a => a.Id);

        // Foreign Keys - Guid references to other services
        builder.Property(a => a.PetId)
            .IsRequired();

        builder.Property(a => a.OwnerId)
            .IsRequired();

        builder.Property(a => a.VeterinarianId)
            .IsRequired();

        // Date and Time Properties
        builder.Property(a => a.AppointmentDate)
            .IsRequired();

        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();

        // String Properties - Required fields
        builder.Property(a => a.AppointmentType)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Checkup");

        builder.Property(a => a.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Scheduled");

        // String Properties - Optional fields
        builder.Property(a => a.Reason)
            .HasMaxLength(500);

        builder.Property(a => a.Notes)
            .HasMaxLength(2000);

        builder.Property(a => a.CancellationReason)
            .HasMaxLength(500);

        // DateTime Properties - Optional
        builder.Property(a => a.ConfirmedDate);

        builder.Property(a => a.CancelledDate);

        // Computed Properties - Don't store in database
        builder.Ignore(a => a.StartDateTime);
        builder.Ignore(a => a.EndDateTime);

        // Indexes for efficient querying
        builder.HasIndex(a => a.AppointmentDate)
            .HasDatabaseName("IX_Appointments_AppointmentDate");

        builder.HasIndex(a => a.VeterinarianId)
            .HasDatabaseName("IX_Appointments_VeterinarianId");

        builder.HasIndex(a => a.PetId)
            .HasDatabaseName("IX_Appointments_PetId");

        builder.HasIndex(a => a.OwnerId)
            .HasDatabaseName("IX_Appointments_OwnerId");

        builder.HasIndex(a => a.Status)
            .HasDatabaseName("IX_Appointments_Status");

        // Audit Properties (inherited from BaseEntity)
        builder.Property(a => a.CreatedDate)
            .IsRequired();

        builder.Property(a => a.UpdatedDate);

        builder.Property(a => a.CreatedBy)
            .HasMaxLength(100);

        builder.Property(a => a.UpdatedBy)
            .HasMaxLength(100);
    }
}
