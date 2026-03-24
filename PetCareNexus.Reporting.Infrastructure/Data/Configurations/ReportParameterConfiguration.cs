// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Reporting.Domain.Entities;

namespace PetCareNexus.Reporting.Infrastructure.Data.Configurations;

public class ReportParameterConfiguration : IEntityTypeConfiguration<ReportParameter>
{
    public void Configure(EntityTypeBuilder<ReportParameter> builder)
    {
        builder.ToTable("ReportParameters");
        builder.HasKey(rp => rp.Id);
        
        builder.Property(rp => rp.ReportId).IsRequired();
        builder.Property(rp => rp.ParameterName).IsRequired().HasMaxLength(100);
        builder.Property(rp => rp.ParameterType).IsRequired().HasMaxLength(50);
        builder.Property(rp => rp.IsRequired).IsRequired();
        builder.Property(rp => rp.DefaultValue).HasMaxLength(200);
        
        builder.Property(rp => rp.CreatedDate).IsRequired();
    }
}
