// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for InventoryTransaction entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public interface IInventoryTransactionRepository
{
    Task<InventoryTransaction?> GetByIdAsync(Guid id);
    Task<IEnumerable<InventoryTransaction>> GetAllAsync();
    Task<InventoryTransaction> AddAsync(InventoryTransaction entity);
    Task<InventoryTransaction> UpdateAsync(InventoryTransaction entity);
    Task DeleteAsync(Guid id);
}
