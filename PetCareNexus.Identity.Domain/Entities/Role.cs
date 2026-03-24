// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Role entity for role-based access control
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Identity.Domain.Entities;

/// <summary>
/// Represents a role in the system used for access control.
/// Roles define what permissions users have (like Admin, Veterinarian, Receptionist, PetOwner).
/// Each role has different access levels to different parts of the system.
/// </summary>
public class Role : BaseEntity
{
    /// <summary>
    /// The name of the role.
    /// Examples: "Admin", "Veterinarian", "Receptionist", "PetOwner"
    /// This must be unique - no two roles can have the same name.
    /// </summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// A description of what this role is for and what permissions it grants.
    /// Example: "Full system administrator with access to all features"
    /// This helps other developers understand what each role is used for.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Whether this role is currently active and can be assigned to users.
    /// Inactive roles cannot be given to new users, but existing users keep them.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Collection of users who have this role.
    /// One role can be assigned to many users.
    /// This is a navigation property used by Entity Framework.
    /// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
