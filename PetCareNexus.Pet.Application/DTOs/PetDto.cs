// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Pet entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for returning pet information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a pet.
/// </summary>
public class PetDto
{
    /// <summary>
    /// Unique identifier for the pet
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the pet's owner
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Pet's name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Type of animal (Dog, Cat, etc.)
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
    /// Pet's age in years (calculated)
    /// </summary>
    public int? AgeInYears { get; set; }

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
    /// Whether the pet is currently an active patient
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Special notes about the pet (optional)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When this pet record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this pet record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Collection of allergies (optional, loaded when requested)
    /// </summary>
    public List<PetAllergyDto>? Allergies { get; set; }

    /// <summary>
    /// Collection of vaccinations (optional, loaded when requested)
    /// </summary>
    public List<VaccinationDto>? Vaccinations { get; set; }
}
