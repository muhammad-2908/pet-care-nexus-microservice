// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Supply entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Data.Configurations;

public class SupplyConfiguration : IEntityTypeConfiguration<Supply>
{
    public void Configure(EntityTypeBuilder<Supply> builder)
    {
        builder.ToTable("Supplies");
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.SupplyName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Category).IsRequired().HasMaxLength(100);
        builder.Property(s => s.SKU).HasMaxLength(50);
        builder.Property(s => s.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(s => s.QuantityInStock).IsRequired();
        builder.Property(s => s.ReorderLevel).IsRequired();
        builder.Property(s => s.StorageLocation).HasMaxLength(100);
        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        
        builder.Property(s => s.CreatedDate).IsRequired();
        builder.Property(s => s.UpdatedDate);
        builder.Property(s => s.CreatedBy).HasMaxLength(100);
        builder.Property(s => s.UpdatedBy).HasMaxLength(100);
    }
}