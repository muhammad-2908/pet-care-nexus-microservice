// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for InvoiceLineItem entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Billing.Domain.Entities;

namespace PetCareNexus.Billing.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the InvoiceLineItem entity is stored in the database.
/// </summary>
public class InvoiceLineItemConfiguration : IEntityTypeConfiguration<InvoiceLineItem>
{
    public void Configure(EntityTypeBuilder<InvoiceLineItem> builder)
    {
        builder.ToTable("InvoiceLineItems");

        builder.HasKey(li => li.Id);

        builder.Property(li => li.InvoiceId)
            .IsRequired();

        builder.Property(li => li.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(li => li.Quantity)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(li => li.UnitPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(li => li.TotalPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(li => li.IsTaxable)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(li => li.ItemCode)
            .HasMaxLength(50);

        builder.Property(li => li.CreatedDate).IsRequired();
        builder.Property(li => li.UpdatedDate);
        builder.Property(li => li.CreatedBy).HasMaxLength(100);
        builder.Property(li => li.UpdatedBy).HasMaxLength(100);
    }
}
