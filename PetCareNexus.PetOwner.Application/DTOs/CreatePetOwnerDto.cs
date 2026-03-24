// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new pet owner
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.PetOwner.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new pet owner.
/// This contains only the fields that the client needs to provide when registering a new owner.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreatePetOwnerDto
{
    /// <summary>
    /// Owner's first name (required)
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's last name (required)
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's email address (required, must be unique)
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Owner's primary phone number (required)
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
    /// How the owner prefers to be contacted (optional, defaults to Email)
    /// </summary>
    public string PreferredContactMethod { get; set; } = "Email";

    /// <summary>
    /// Additional notes about the owner (optional)
    /// </summary>
    public string? Notes { get; set; }
}
