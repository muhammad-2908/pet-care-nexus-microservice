// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Reporting.Domain.Entities;

namespace PetCareNexus.Reporting.Infrastructure.Repositories;

public interface IReportParameterRepository
{
    Task<ReportParameter?> GetByIdAsync(Guid id);
    Task<IEnumerable<ReportParameter>> GetAllAsync();
    Task<ReportParameter> AddAsync(ReportParameter entity);
    Task<ReportParameter> UpdateAsync(ReportParameter entity);
    Task DeleteAsync(Guid id);
}
