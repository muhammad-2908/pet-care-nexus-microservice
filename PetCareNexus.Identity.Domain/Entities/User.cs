// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: User entity representing system users (admins, vets, receptionists, pet owners)
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Identity.Domain.Entities;

/// <summary>
/// Represents a user in the Wisdom Pet Medicine system.
/// A user can be an administrator, veterinarian, receptionist, or pet owner.
/// Each user has login credentials and basic profile information.
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// The user's email address.
    /// This is used for logging in and must be unique across all users.
    /// Example: john.doe@example.com
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The user's hashed password.
    /// We never store passwords in plain text for security reasons.
    /// This contains the encrypted version of the password.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// The user's first name.
    /// Example: John
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// The user's last name.
    /// Example: Doe
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// The user's full name (first name + last name combined).
    /// This is calculated automatically and not stored in the database.
    /// Example: John Doe
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// The user's phone number.
    /// Optional - not all users need to provide a phone number.
    /// Example: (555) 123-4567
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Whether the user account is currently active.
    /// Inactive accounts cannot log in to the system.
    /// This allows disabling accounts without deleting them.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the user last successfully logged in.
    /// Null if the user has never logged in.
    /// Useful for security monitoring and identifying inactive accounts.
    /// </summary>
    public DateTime? LastLoginDate { get; set; }

    /// <summary>
    /// Number of failed login attempts.
    /// Used for security - accounts get locked after too many failed attempts.
    /// Resets to zero after a successful login.
    /// </summary>
    public int FailedLoginAttempts { get; set; } = 0;

    /// <summary>
    /// When the account was locked due to too many failed login attempts.
    /// Null if the account is not currently locked.
    /// </summary>
    public DateTime? LockedOutUntil { get; set; }

    /// <summary>
    /// Whether the user's email address has been verified.
    /// Some systems send a verification email after registration.
    /// </summary>
    public bool EmailVerified { get; set; } = false;

    /// <summary>
    /// The roles assigned to this user.
    /// A user can have multiple roles (for example, someone could be both a vet and an admin).
    /// This is a navigation property - Entity Framework uses it to load the user's roles.
    /// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
