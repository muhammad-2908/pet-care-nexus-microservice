// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new pet
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new pet.
/// This contains only the fields that the client needs to provide when registering a new pet.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreatePetDto
{
    /// <summary>
    /// Reference to the pet's owner (required)
    /// </summary>
    public Guid OwnerId { get; set; }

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
    /// Special notes about the pet (optional)
    /// </summary>
    public string? Notes { get; set; }
}
