// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Medication entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Data.Configurations;

public class MedicationConfiguration : IEntityTypeConfiguration<Medication>
{
    public void Configure(EntityTypeBuilder<Medication> builder)
    {
        builder.ToTable("Medications");
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.MedicationName).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Manufacturer).IsRequired().HasMaxLength(200);
        builder.Property(m => m.SKU).HasMaxLength(50);
        builder.Property(m => m.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(m => m.QuantityInStock).IsRequired();
        builder.Property(m => m.ReorderLevel).IsRequired();
        builder.Property(m => m.StorageLocation).HasMaxLength(100);
        builder.Property(m => m.RequiresPrescription).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        
        builder.Property(m => m.CreatedDate).IsRequired();
        builder.Property(m => m.UpdatedDate);
        builder.Property(m => m.CreatedBy).HasMaxLength(100);
        builder.Property(m => m.UpdatedBy).HasMaxLength(100);
    }
}