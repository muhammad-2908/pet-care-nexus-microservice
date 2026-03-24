// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for PetOwner entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.PetOwner.Application.DTOs;

/// <summary>
/// Data transfer object for returning pet owner information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a pet owner.
/// </summary>
public class PetOwnerDto
{
    /// <summary>
    /// Unique identifier for the pet owner
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Owner's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's full name (first + last)
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Owner's primary phone number
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Owner's alternate phone number (optional)
    /// </summary>
    public string? AlternatePhone { get; set; }

    /// <summary>
    /// Owner's street address (optional)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Owner's city (optional)
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Owner's state (optional)
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Owner's ZIP code (optional)
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// How the owner prefers to be contacted
    /// </summary>
    public string PreferredContactMethod { get; set; } = "Email";

    /// <summary>
    /// Whether the owner's account is active
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Additional notes about the owner (optional)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When this owner record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this owner record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
