// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Vaccination entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for returning vaccination information.
/// This is what gets sent to the client when viewing vaccination records.
/// </summary>
public class VaccinationDto
{
    /// <summary>
    /// Unique identifier for the vaccination record
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the pet that received this vaccination
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// Name of the vaccine administered
    /// </summary>
    public string VaccineName { get; set; } = string.Empty;

    /// <summary>
    /// Date when the vaccine was given
    /// </summary>
    public DateTime DateAdministered { get; set; }

    /// <summary>
    /// Date when the next booster shot is due (optional)
    /// </summary>
    public DateTime? NextDueDate { get; set; }

    /// <summary>
    /// Reference to the veterinarian who administered the vaccine (optional)
    /// </summary>
    public Guid? VeterinarianId { get; set; }

    /// <summary>
    /// Additional notes about this vaccination (optional)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When this vaccination record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this vaccination record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
