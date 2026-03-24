// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for examination business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Interface defining business logic operations for examinations.
/// This is the contract that defines what operations we can perform on examination data.
/// Think of it as the "menu" of business operations available for examinations.
/// </summary>
public interface IExaminationService
{
    /// <summary>
    /// Gets a single examination by its unique ID.
    /// Returns null if the examination doesn't exist.
    /// </summary>
    /// <param name="id">The unique identifier of the examination</param>
    /// <returns>Examination information if found, null otherwise</returns>
    Task<ExaminationDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all examinations in the system.
    /// </summary>
    /// <returns>List of all examinations</returns>
    Task<IEnumerable<ExaminationDto>> GetAllAsync();

    /// <summary>
    /// Gets all examinations for a specific pet.
    /// Useful for viewing a pet's medical history.
    /// </summary>
    /// <param name="petId">The ID of the pet</param>
    /// <returns>List of examinations for the specified pet</returns>
    Task<IEnumerable<ExaminationDto>> GetByPetIdAsync(Guid petId);

    /// <summary>
    /// Gets all examinations performed by a specific veterinarian.
    /// </summary>
    /// <param name="veterinarianId">The ID of the veterinarian</param>
    /// <returns>List of examinations performed by the specified veterinarian</returns>
    Task<IEnumerable<ExaminationDto>> GetByVeterinarianIdAsync(Guid veterinarianId);

    /// <summary>
    /// Gets the examination associated with a specific appointment.
    /// </summary>
    /// <param name="appointmentId">The ID of the appointment</param>
    /// <returns>The examination if found, null otherwise</returns>
    Task<ExaminationDto?> GetByAppointmentIdAsync(Guid appointmentId);

    /// <summary>
    /// Creates a new examination record.
    /// </summary>
    /// <param name="createDto">Information for the new examination</param>
    /// <returns>The newly created examination with ID assigned</returns>
    Task<ExaminationDto> CreateAsync(CreateExaminationDto createDto);

    /// <summary>
    /// Updates an existing examination's information.
    /// </summary>
    /// <param name="id">The ID of the examination to update</param>
    /// <param name="updateDto">The updated information</param>
    /// <returns>The updated examination information</returns>
    Task<ExaminationDto> UpdateAsync(Guid id, UpdateExaminationDto updateDto);

    /// <summary>
    /// Permanently deletes an examination from the system.
    /// This will also delete all associated diagnoses, prescriptions, and treatment plans.
    /// </summary>
    /// <param name="id">The ID of the examination to delete</param>
    Task DeleteAsync(Guid id);
}
