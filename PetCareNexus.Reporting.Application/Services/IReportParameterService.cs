// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Reporting.Application.DTOs;

namespace PetCareNexus.Reporting.Application.Services;

public interface IReportParameterService
{
    Task<ReportParameterDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ReportParameterDto>> GetAllAsync();
    Task<ReportParameterDto> CreateAsync(CreateReportParameterDto createDto);
    Task<ReportParameterDto> UpdateAsync(Guid id, UpdateReportParameterDto updateDto);
    Task DeleteAsync(Guid id);
}
