// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for pet allergy business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Pet.Application.DTOs;

namespace PetCareNexus.Pet.Application.Services;

/// <summary>
/// Interface defining business logic operations for pet allergies.
/// </summary>
public interface IPetAllergyService
{
    Task<PetAllergyDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PetAllergyDto>> GetAllAsync();
    Task<IEnumerable<PetAllergyDto>> GetByPetIdAsync(Guid petId);
    Task<PetAllergyDto> CreateAsync(CreatePetAllergyDto createDto);
    Task<PetAllergyDto> UpdateAsync(Guid id, UpdatePetAllergyDto updateDto);
    Task DeleteAsync(Guid id);
}
