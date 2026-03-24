// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for diagnosis business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Repositories;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Implementation of diagnosis business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// </summary>
public class DiagnosisService : IDiagnosisService
{
    private readonly IDiagnosisRepository _repository;
    private readonly IMapper _mapper;

    public DiagnosisService(IDiagnosisRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DiagnosisDto?> GetByIdAsync(Guid id)
    {
        var diagnosis = await _repository.GetByIdAsync(id);
        return diagnosis == null ? null : _mapper.Map<DiagnosisDto>(diagnosis);
    }

    public async Task<IEnumerable<DiagnosisDto>> GetAllAsync()
    {
        var diagnoses = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<DiagnosisDto>>(diagnoses);
    }

    public async Task<IEnumerable<DiagnosisDto>> GetByExaminationIdAsync(Guid examinationId)
    {
        var diagnoses = await _repository.GetByExaminationIdAsync(examinationId);
        return _mapper.Map<IEnumerable<DiagnosisDto>>(diagnoses);
    }

    public async Task<DiagnosisDto> CreateAsync(CreateDiagnosisDto createDto)
    {
        var diagnosis = _mapper.Map<Diagnosis>(createDto);
        var created = await _repository.AddAsync(diagnosis);
        return _mapper.Map<DiagnosisDto>(created);
    }

    public async Task<DiagnosisDto> UpdateAsync(Guid id, UpdateDiagnosisDto updateDto)
    {
        var diagnosis = await _repository.GetByIdAsync(id);
        if (diagnosis == null)
        {
            throw new KeyNotFoundException($"Diagnosis with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, diagnosis);
        var updated = await _repository.UpdateAsync(diagnosis);
        return _mapper.Map<DiagnosisDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var diagnosis = await _repository.GetByIdAsync(id);
        if (diagnosis == null)
        {
            throw new KeyNotFoundException($"Diagnosis with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
