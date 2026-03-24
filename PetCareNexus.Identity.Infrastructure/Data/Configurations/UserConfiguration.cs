// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entity Framework configuration for User entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareNexus.Identity.Domain.Entities;

namespace PetCareNexus.Identity.Infrastructure.Data.Configurations;

/// <summary>
/// Configures how the User entity is stored in the database.
/// This defines table structure, column types, constraints, and indexes.
/// Think of it as creating the blueprint for the Users table in SQL.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Define the table name in the database
        builder.ToTable("Users");

        // Configure the primary key (unique identifier for each user)
        builder.HasKey(u => u.Id);

        // Email configuration
        // - Required: cannot be null or empty
        // - Max length: 256 characters
        // - Unique: no two users can have the same email
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        // Password hash configuration
        // - Required: every user must have a password
        // - Max length: 500 characters (bcrypt hashes are quite long)
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        // First name configuration
        // - Required: we need to know the user's first name
        // - Max length: 100 characters
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        // Last name configuration
        // - Required: we need to know the user's last name
        // - Max length: 100 characters
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        // Phone number configuration
        // - Optional: users don't have to provide a phone number
        // - Max length: 20 characters (enough for international formats)
        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20);

        // IsActive configuration
        // - Required: we need to know if the account is active
        // - Default: true (accounts are active by default)
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // LastLoginDate configuration
        // - Optional: null until the user logs in for the first time
        builder.Property(u => u.LastLoginDate)
            .IsRequired(false);

        // FailedLoginAttempts configuration
        // - Required: tracks security
        // - Default: 0 (no failed attempts initially)
        builder.Property(u => u.FailedLoginAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        // LockedOutUntil configuration
        // - Optional: null unless the account is locked
        builder.Property(u => u.LockedOutUntil)
            .IsRequired(false);

        // EmailVerified configuration
        // - Required: we need to know if email is verified
        // - Default: false (email is not verified initially)
        builder.Property(u => u.EmailVerified)
            .IsRequired()
            .HasDefaultValue(false);

        // CreatedDate configuration
        // - Required: we track when the account was created
        // - Default: current UTC time
        builder.Property(u => u.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // UpdatedDate configuration
        // - Optional: null until the record is updated
        builder.Property(u => u.UpdatedDate)
            .IsRequired(false);

        // Configure the relationship with UserRoles
        // One user can have many roles (one-to-many relationship)
        builder.HasMany(u => u.UserRoles)
            .WithOne(ur => ur.User)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade); // If we delete a user, delete their role assignments too

        // Ignore the computed property FullName (it's not stored in database)
        builder.Ignore(u => u.FullName);
    }
}
