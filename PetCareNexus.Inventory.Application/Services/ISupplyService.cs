// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for supply business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Application.DTOs;

namespace PetCareNexus.Inventory.Application.Services;

public interface ISupplyService
{
    Task<SupplyDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<SupplyDto>> GetAllAsync();
    Task<SupplyDto> CreateAsync(CreateSupplyDto createDto);
    Task<SupplyDto> UpdateAsync(Guid id, UpdateSupplyDto updateDto);
    Task DeleteAsync(Guid id);
}
