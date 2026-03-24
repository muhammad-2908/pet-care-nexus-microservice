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

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.RecipientId).IsRequired();
        builder.Property(n => n.RecipientEmail).IsRequired().HasMaxLength(256);
        builder.Property(n => n.RecipientPhone).HasMaxLength(20);
        builder.Property(n => n.NotificationType).IsRequired().HasMaxLength(50);
        builder.Property(n => n.Channel).IsRequired().HasMaxLength(50);
        builder.Property(n => n.Subject).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Message).IsRequired();
        builder.Property(n => n.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Pending");
        builder.Property(n => n.Priority).IsRequired().HasDefaultValue(3);
        
        builder.Property(n => n.CreatedDate).IsRequired();
    }
}
