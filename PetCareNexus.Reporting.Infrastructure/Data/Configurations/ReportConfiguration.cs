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

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.ReportName).IsRequired().HasMaxLength(200);
        builder.HasIndex(r => r.ReportName).IsUnique();
        builder.Property(r => r.ReportType).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Description).IsRequired().HasMaxLength(500);
        builder.Property(r => r.Query);
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        
        builder.HasMany(r => r.ReportParameters)
            .WithOne(rp => rp.Report)
            .HasForeignKey(rp => rp.ReportId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(r => r.CreatedDate).IsRequired();
    }
}
