// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for InventoryTransaction entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Data.Configurations;

public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransactions");
        builder.HasKey(it => it.Id);
        
        builder.Property(it => it.TransactionType).IsRequired().HasMaxLength(50);
        builder.Property(it => it.Quantity).IsRequired();
        builder.Property(it => it.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Property(it => it.Notes).HasMaxLength(500);
        builder.Property(it => it.TransactionDate).IsRequired();
        
        builder.Property(it => it.CreatedDate).IsRequired();
        builder.Property(it => it.UpdatedDate);
        builder.Property(it => it.CreatedBy).HasMaxLength(100);
        builder.Property(it => it.UpdatedBy).HasMaxLength(100);
    }
}