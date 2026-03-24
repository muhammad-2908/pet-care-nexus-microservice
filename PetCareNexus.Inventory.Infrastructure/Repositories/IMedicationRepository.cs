// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Medication entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Inventory.Domain.Entities;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public interface IMedicationRepository
{
    Task<Medication?> GetByIdAsync(Guid id);
    Task<IEnumerable<Medication>> GetAllAsync();
    Task<Medication> AddAsync(Medication entity);
    Task<Medication> UpdateAsync(Medication entity);
    Task DeleteAsync(Guid id);
}
