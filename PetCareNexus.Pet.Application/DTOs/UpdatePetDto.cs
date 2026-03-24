// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing pet
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing pet.
/// This contains fields that can be updated after a pet is created.
/// Note: OwnerId cannot be updated to prevent accidental ownership transfers.
/// </summary>
public class UpdatePetDto
{
    /// <summary>
    /// Pet's name (required)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Type of animal (required)
    /// </summary>
    public string Species { get; set; } = string.Empty;

    /// <summary>
    /// Breed of the pet (optional)
    /// </summary>
    public string? Breed { get; set; }

    /// <summary>
    /// Pet's gender (optional)
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// Pet's date of birth (optional)
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// Pet's color (optional)
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Pet's weight in pounds (optional)
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// Microchip identification number (optional)
    /// </summary>
    public string? MicrochipNumber { get; set; }

    /// <summary>
    /// Whether the pet is currently an active patient (required)
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Special notes about the pet (optional)
    /// </summary>
    public string? Notes { get; set; }
}
