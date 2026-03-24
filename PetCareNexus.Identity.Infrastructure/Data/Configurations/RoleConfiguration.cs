// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for Role entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Identity.Domain.Entities;

namespace PetCareNexus.Identity.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the Role entity is stored in the database.
/// Roles define user permissions (Admin, Veterinarian, Receptionist, etc.)
/// </summary>
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // Define the table name in the database
        builder.ToTable("Roles");

        // Configure the primary key
        builder.HasKey(r => r.Id);

        // RoleName configuration
        // - Required: every role must have a name
        // - Max length: 50 characters
        // - Unique: no two roles can have the same name
        builder.Property(r => r.RoleName)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.RoleName)
            .IsUnique();

        // Description configuration
        // - Optional: description helps explain what the role is for
        // - Max length: 500 characters
        builder.Property(r => r.Description)
            .HasMaxLength(500);

        // CreatedDate configuration
        builder.Property(r => r.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Configure the relationship with UserRoles
        // One role can be assigned to many users (one-to-many relationship)
        builder.HasMany(r => r.UserRoles)
            .WithOne(ur => ur.Role)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict); // Don't allow deleting a role if it's assigned to users

        // Seed initial roles
        // These are the default roles that should exist in every installation
        builder.HasData(
            new Role
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                RoleName = "Administrator",
                Description = "Full system access - can manage all aspects of the clinic",
                CreatedDate = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                RoleName = "Veterinarian",
                Description = "Can view and manage appointments, medical records, and prescriptions",
                CreatedDate = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                RoleName = "Receptionist",
                Description = "Can schedule appointments, register pet owners and pets, process payments",
                CreatedDate = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                RoleName = "PetOwner",
                Description = "Can view their pet health records, book appointments, and view billing",
                CreatedDate = DateTime.UtcNow
            }
        );
    }
}
