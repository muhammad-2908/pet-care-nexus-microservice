// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Pet allergy entity representing allergies and sensitivities
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Pet.Domain.Entities;

/// <summary>
/// Represents an allergy or sensitivity that a pet has.
/// Allergies are critical to track because they affect treatment decisions.
/// For example, if a pet is allergic to penicillin, we must use alternative antibiotics.
/// </summary>
public class PetAllergy : BaseEntity
{
    /// <summary>
    /// Reference to the pet that has this allergy.
    /// Links this allergy record to a specific pet.
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// The type or category of allergy.
    /// Example: Food, Medication, Environmental
    /// </summary>
    public string AllergyType { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the allergy.
    /// Example: "Allergic to chicken-based foods", "Penicillin allergy", "Grass pollen"
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// How severe the allergic reaction is.
    /// Example: Mild, Moderate, Severe, Life-threatening
    /// Severity helps veterinarians understand how carefully to avoid the allergen.
    /// </summary>
    public string? Severity { get; set; }

    /// <summary>
    /// Navigation property back to the pet.
    /// Allows Entity Framework to load the pet information when needed.
    /// </summary>
    public virtual Pet? Pet { get; set; }
}
