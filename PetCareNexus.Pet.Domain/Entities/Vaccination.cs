// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Vaccination entity representing immunization records
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Pet.Domain.Entities;

/// <summary>
/// Represents a vaccination record for a pet.
/// Vaccinations protect pets from diseases and are often required by law.
/// We track what vaccines were given, when, and when boosters are due.
/// </summary>
public class Vaccination : BaseEntity
{
    /// <summary>
    /// Reference to the pet that received this vaccination.
    /// Links this vaccination record to a specific pet.
    /// </summary>
    public Guid PetId { get; set; }

    /// <summary>
    /// The name of the vaccine administered.
    /// Example: Rabies, DHPP (Distemper/Parvo), FVRCP (Feline Distemper)
    /// </summary>
    public string VaccineName { get; set; } = string.Empty;

    /// <summary>
    /// When the vaccine was given to the pet.
    /// This is the official date for the vaccination record.
    /// </summary>
    public DateTime DateAdministered { get; set; }

    /// <summary>
    /// When the next booster shot is due.
    /// Many vaccines need to be repeated periodically (annually, every 3 years, etc.)
    /// This helps us remind owners when vaccines are due.
    /// </summary>
    public DateTime? NextDueDate { get; set; }

    /// <summary>
    /// Reference to the veterinarian who administered the vaccine.
    /// This connects to a User in the Identity Service.
    /// We store the ID but don't have a direct relationship since it's in another database.
    /// </summary>
    public Guid? VeterinarianId { get; set; }

    /// <summary>
    /// Additional notes about this vaccination.
    /// Could include batch number, manufacturer, any reactions, etc.
    /// Example: "Batch #12345, Pfizer", "Mild soreness at injection site"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property back to the pet.
    /// Allows Entity Framework to load the pet information when needed.
    /// </summary>
    public virtual Pet? Pet { get; set; }
}
