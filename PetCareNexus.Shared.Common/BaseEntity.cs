// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Base class for all domain entities in the system
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Common;

/// <summary>
/// Base class that all domain entities inherit from.
/// Provides common properties like unique identifier and timestamps.
/// Think of this as the foundation that every data record in our system is built upon.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for this entity.
    /// Every record gets its own special ID number (using GUID format for global uniqueness).
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// When this record was created in the database.
    /// Automatically set to the current date and time when the record is first saved.
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this record was last modified.
    /// Gets updated every time the record is changed.
    /// Can be null if the record has never been updated.
    /// </summary>
    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Who created this record.
    /// Stores the user's ID or name who originally created this data.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Who last modified this record.
    /// Stores the user's ID or name who most recently updated this data.
    /// </summary>
    public string? UpdatedBy { get; set; }
}
