// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for medication business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Application.DTOs;

namespace PetCareNexus.Inventory.Application.Services;

public interface IMedicationService
{
    Task<MedicationDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<MedicationDto>> GetAllAsync();
    Task<MedicationDto> CreateAsync(CreateMedicationDto createDto);
    Task<MedicationDto> UpdateAsync(Guid id, UpdateMedicationDto updateDto);
    Task DeleteAsync(Guid id);
}
