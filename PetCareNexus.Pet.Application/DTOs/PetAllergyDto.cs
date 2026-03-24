// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for PetAllergy entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for returning pet allergy information.
/// This is what gets sent to the client when viewing allergy records.
/// </summary>
public class PetAllergyDto
{
    /// <summary>
    /// Unique identifier for the allergy record
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the pet that has this allergy
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Type or category of allergy
    /// </summary>
    public string AllergyType { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the allergy
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Severity of the allergic reaction (optional)
    /// </summary>
    public string? Severity { get; set; }

    /// <summary>
    /// When this allergy record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this allergy record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
