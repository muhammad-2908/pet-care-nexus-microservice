// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing vaccination record
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Pet.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing vaccination record.
/// This contains fields that can be updated after a vaccination is recorded.
/// </summary>
public class UpdateVaccinationDto
{
    /// <summary>
    /// Name of the vaccine administered (required)
    /// </summary>
    public string VaccineName { get; set; } = string.Empty;

    /// <summary>
    /// Date when the vaccine was given (required)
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
}
