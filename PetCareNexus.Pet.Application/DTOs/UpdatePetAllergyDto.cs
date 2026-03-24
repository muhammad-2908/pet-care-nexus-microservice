// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing pet allergy record
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing pet allergy record.
/// This contains fields that can be updated after an allergy is recorded.
/// </summary>
public class UpdatePetAllergyDto
{
    /// <summary>
    /// Type or category of allergy (required)
    /// </summary>
    public string AllergyType { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the allergy (required)
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Severity of the allergic reaction (optional)
    /// </summary>
    public string? Severity { get; set; }
}
