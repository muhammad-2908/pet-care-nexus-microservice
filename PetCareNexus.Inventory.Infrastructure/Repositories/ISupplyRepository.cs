// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Supply entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public interface ISupplyRepository
{
    Task<Supply?> GetByIdAsync(Guid id);
    Task<IEnumerable<Supply>> GetAllAsync();
    Task<Supply> AddAsync(Supply entity);
    Task<Supply> UpdateAsync(Supply entity);
    Task DeleteAsync(Guid id);
}
