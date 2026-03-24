// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Junction entity linking Users and Roles (many-to-many relationship)
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Identity.Domain.Entities;

/// <summary>
/// Links users to their assigned roles.
/// This creates a many-to-many relationship: one user can have many roles,
/// and one role can be assigned to many users.
/// For example, a user could be both a Veterinarian and an Admin.
/// </summary>
public class UserRole : BaseEntity
{
    /// <summary>
    /// The ID of the user this role is assigned to.
    /// Links to the User table.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The ID of the role being assigned.
    /// Links to the Role table.
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// When this role was assigned to the user.
    /// Useful for auditing when permissions were granted.
    /// </summary>
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned this role to the user.
    /// Could be the user ID of an administrator who made the assignment.
    /// </summary>
    public string? AssignedBy { get; set; }

    /// <summary>
    /// Navigation property to the user.
    /// Entity Framework uses this to load the full user information when needed.
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// Navigation property to the role.
    /// Entity Framework uses this to load the full role information when needed.
    /// </summary>
    public virtual Role Role { get; set; } = null!;
}
