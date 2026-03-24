// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Pet entity representing animal patients in the system
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Pet.Domain.Entities;

/// <summary>
/// Represents a pet (animal patient) in the Wisdom Pet Medicine system.
/// Each pet is linked to an owner and has medical history, vaccinations, and allergy information.
/// This is the central entity for all pet-related information.
/// </summary>
public class Pet : BaseEntity
{
    /// <summary>
    /// Reference to the pet's owner.
    /// This connects the pet to a PetOwner in the PetOwner Service.
    /// We store the ID but don't have a direct relationship since it's in another database.
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// The pet's name.
    /// Example: Buddy, Whiskers, Max
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The type of animal.
    /// Example: Dog, Cat, Bird, Rabbit, etc.
    /// </summary>
    public string Species { get; set; } = string.Empty;

    /// <summary>
    /// The specific breed of the pet.
    /// Example: Golden Retriever, Persian Cat, Parakeet
    /// Optional because mixed breeds or unknown breeds are common.
    /// </summary>
    public string? Breed { get; set; }

    /// <summary>
    /// The pet's gender.
    /// Example: Male, Female, Unknown
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// When the pet was born.
    /// Used to calculate the pet's age for medical purposes.
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// The pet's age in years (calculated from DateOfBirth).
    /// This is computed automatically and not stored in the database.
    /// Returns null if DateOfBirth is not set.
    /// </summary>
    public int? AgeInYears
    {
        get
        {
            if (!DateOfBirth.HasValue) return null;
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Value.Year;
            if (DateOfBirth.Value.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    /// <summary>
    /// The pet's fur/feather/scale color.
    /// Example: Brown, Black and White, Tabby
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// The pet's weight in pounds.
    /// Important for medication dosing and health monitoring.
    /// Example: 45.5 (for a 45.5 lb dog)
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// The pet's microchip identification number.
    /// Microchips help identify lost pets and prove ownership.
    /// Example: 985141001234567
    /// </summary>
    public string? MicrochipNumber { get; set; }

    /// <summary>
    /// Whether the pet is currently an active patient.
    /// Inactive pets might be deceased or no longer coming to the clinic.
    /// We keep their records for historical purposes.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Special notes about the pet.
    /// Could include behavioral notes, special handling requirements, etc.
    /// Example: "Nervous around other dogs", "Needs muzzle for exams"
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Collection of allergies this pet has.
    /// Allergies are important to track to avoid dangerous reactions.
    /// </summary>
    public virtual ICollection<PetAllergy> Allergies { get; set; } = new List<PetAllergy>();

    /// <summary>
    /// Collection of vaccinations this pet has received.
    /// Vaccination records are required by law and important for health.
    /// </summary>
    public virtual ICollection<Vaccination> Vaccinations { get; set; } = new List<Vaccination>();
}
