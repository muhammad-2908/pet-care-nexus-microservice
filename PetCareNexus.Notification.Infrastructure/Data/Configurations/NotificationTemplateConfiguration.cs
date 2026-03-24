// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Notification.Domain.Entities;

namespace PetCareNexus.Notification.Infrastructure.Data.Configurations;

public class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("NotificationTemplates");
        builder.HasKey(nt => nt.Id);
        
        builder.Property(nt => nt.TemplateName).IsRequired().HasMaxLength(100);
        builder.HasIndex(nt => nt.TemplateName).IsUnique();
        builder.Property(nt => nt.TemplateType).IsRequired().HasMaxLength(50);
        builder.Property(nt => nt.Subject).IsRequired().HasMaxLength(200);
        builder.Property(nt => nt.Body).IsRequired();
        builder.Property(nt => nt.IsActive).IsRequired().HasDefaultValue(true);
        
        builder.Property(nt => nt.CreatedDate).IsRequired();
    }
}
