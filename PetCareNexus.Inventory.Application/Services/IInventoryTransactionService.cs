// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for inventorytransaction business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Application.DTOs;

namespace PetCareNexus.Inventory.Application.Services;

public interface IInventoryTransactionService
{
    Task<InventoryTransactionDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<InventoryTransactionDto>> GetAllAsync();
    Task<InventoryTransactionDto> CreateAsync(CreateInventoryTransactionDto createDto);
    Task<InventoryTransactionDto> UpdateAsync(Guid id, UpdateInventoryTransactionDto updateDto);
    Task DeleteAsync(Guid id);
}
