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

public class ReportParameterService : IReportParameterService
{
    private readonly IReportParameterRepository _repository;
    private readonly IMapper _mapper;

    public ReportParameterService(IReportParameterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ReportParameterDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<ReportParameterDto>(entity);
    }

    public async Task<IEnumerable<ReportParameterDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ReportParameterDto>>(entities);
    }

    public async Task<ReportParameterDto> CreateAsync(CreateReportParameterDto createDto)
    {
        var entity = _mapper.Map<ReportParameter>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<ReportParameterDto>(created);
    }

    public async Task<ReportParameterDto> UpdateAsync(Guid id, UpdateReportParameterDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"ReportParameter with ID '{id}' not found.");
        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<ReportParameterDto>(updated);
    }

    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}
