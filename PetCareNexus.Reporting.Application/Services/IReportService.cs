// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Reporting.Application.DTOs;

namespace PetCareNexus.Reporting.Application.Services;

public interface IReportService
{
    Task<ReportDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ReportDto>> GetAllAsync();
    Task<ReportDto> CreateAsync(CreateReportDto createDto);
    Task<ReportDto> UpdateAsync(Guid id, UpdateReportDto updateDto);
    Task DeleteAsync(Guid id);
}
