// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for UserRole entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Identity.Domain.Entities;

namespace PetCareNexus.Identity.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the UserRole entity is stored in the database.
/// This is a junction table that connects users to their roles.
/// A user can have multiple roles, and a role can be assigned to multiple users.
/// </summary>
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        // Define the table name in the database
        builder.ToTable("UserRoles");

        // Configure the primary key
        builder.HasKey(ur => ur.Id);

        // Configure foreign key to User
        // - Required: every UserRole must reference a valid User
        builder.Property(ur => ur.UserId)
            .IsRequired();

        // Configure foreign key to Role
        // - Required: every UserRole must reference a valid Role
        builder.Property(ur => ur.RoleId)
            .IsRequired();

        // Create a composite index on UserId and RoleId
        // This ensures fast lookups and prevents duplicate assignments
        // (the same user cannot be assigned the same role twice)
        builder.HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique();

        // Configure relationship with User
        // Many UserRoles can belong to one User
        builder.HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade); // If user is deleted, delete their role assignments

        // Configure relationship with Role
        // Many UserRoles can belong to one Role
        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict); // Don't allow deleting a role if it's assigned to users

        // CreatedDate configuration
        builder.Property(ur => ur.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
