// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Reporting.Domain.Entities;

namespace PetCareNexus.Reporting.Infrastructure.Repositories;

public interface IReportRepository
{
    Task<Report?> GetByIdAsync(Guid id);
    Task<IEnumerable<Report>> GetAllAsync();
    Task<Report> AddAsync(Report entity);
    Task<Report> UpdateAsync(Report entity);
    Task DeleteAsync(Guid id);
}
