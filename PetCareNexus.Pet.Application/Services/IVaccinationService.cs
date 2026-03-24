// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for vaccination business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Pet.Application.DTOs;

namespace PetCareNexus.Pet.Application.Services;

/// <summary>
/// Interface defining business logic operations for vaccinations.
/// </summary>
public interface IVaccinationService
{
    Task<VaccinationDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<VaccinationDto>> GetAllAsync();
    Task<IEnumerable<VaccinationDto>> GetByPetIdAsync(Guid petId);
    Task<IEnumerable<VaccinationDto>> GetDueVaccinationsAsync(DateTime? asOfDate = null);
    Task<VaccinationDto> CreateAsync(CreateVaccinationDto createDto);
    Task<VaccinationDto> UpdateAsync(Guid id, UpdateVaccinationDto updateDto);
    Task DeleteAsync(Guid id);
}
