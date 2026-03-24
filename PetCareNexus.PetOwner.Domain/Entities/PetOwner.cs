// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Pet owner entity representing pet owners in the system
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.PetOwner.Domain.Entities;

/// <summary>
/// Represents a pet owner in the Wisdom Pet Medicine system.
/// A pet owner is a client who owns one or more pets that receive veterinary care.
/// This entity stores all the contact and personal information we need to reach the owner.
/// </summary>
public class PetOwner : BaseEntity
{
    /// <summary>
    /// The owner's first name.
    /// Example: Sarah
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// The owner's last name.
    /// Example: Johnson
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// The owner's full name (first name + last name combined).
    /// This is calculated automatically and not stored in the database.
    /// Example: Sarah Johnson
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// The owner's email address.
    /// This is used for communications and must be unique across all owners.
    /// Example: sarah.johnson@email.com
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The owner's primary phone number.
    /// This is the main number we use to contact them.
    /// Example: (555) 123-4567
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// An alternate phone number for the owner.
    /// Optional - used as a backup if we can't reach them on primary phone.
    /// Example: (555) 987-6543
    /// </summary>
    public string? AlternatePhone { get; set; }

    /// <summary>
    /// Street address of the owner.
    /// Example: 123 Main Street, Apt 4B
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// City where the owner lives.
    /// Example: Springfield
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// State or province where the owner lives.
    /// Example: CA (for California)
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Postal/ZIP code for the owner's address.
    /// Example: 90210
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// How the owner prefers to be contacted.
    /// Options: Email, Phone, SMS
    /// We respect this preference when sending non-urgent communications.
    /// </summary>
    public string PreferredContactMethod { get; set; } = "Email";

    /// <summary>
    /// Whether the owner's account is currently active.
    /// Inactive accounts might be old clients who no longer come to the clinic.
    /// We keep their data for historical purposes but mark them as inactive.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Additional notes about the owner.
    /// Could include special instructions, preferences, or important information.
    /// Example: "Prefers morning appointments" or "Ask for Dr. Smith"
    /// </summary>
    public string? Notes { get; set; }
}
