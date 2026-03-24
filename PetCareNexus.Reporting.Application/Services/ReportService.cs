// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Reporting.Application.DTOs;
using PetCareNexus.Reporting.Domain.Entities;
using PetCareNexus.Reporting.Infrastructure.Repositories;

namespace PetCareNexus.Reporting.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _repository;
    private readonly IMapper _mapper;

    public ReportService(IReportRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ReportDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<ReportDto>(entity);
    }

    public async Task<IEnumerable<ReportDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ReportDto>>(entities);
    }

    public async Task<ReportDto> CreateAsync(CreateReportDto createDto)
    {
        var entity = _mapper.Map<Report>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<ReportDto>(created);
    }

    public async Task<ReportDto> UpdateAsync(Guid id, UpdateReportDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Report with ID '{id}' not found.");
        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<ReportDto>(updated);
    }

    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}
