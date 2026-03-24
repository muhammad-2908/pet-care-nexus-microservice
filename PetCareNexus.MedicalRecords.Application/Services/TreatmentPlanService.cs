// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for treatment plan business logic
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
/// Implementation of treatment plan business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// </summary>
public class TreatmentPlanService : ITreatmentPlanService
{
    private readonly ITreatmentPlanRepository _repository;
    private readonly IMapper _mapper;

    public TreatmentPlanService(ITreatmentPlanRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TreatmentPlanDto?> GetByIdAsync(Guid id)
    {
        var treatmentPlan = await _repository.GetByIdAsync(id);
        return treatmentPlan == null ? null : _mapper.Map<TreatmentPlanDto>(treatmentPlan);
    }

    public async Task<IEnumerable<TreatmentPlanDto>> GetAllAsync()
    {
        var treatmentPlans = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<TreatmentPlanDto>>(treatmentPlans);
    }

    public async Task<IEnumerable<TreatmentPlanDto>> GetByExaminationIdAsync(Guid examinationId)
    {
        var treatmentPlans = await _repository.GetByExaminationIdAsync(examinationId);
        return _mapper.Map<IEnumerable<TreatmentPlanDto>>(treatmentPlans);
    }

    public async Task<IEnumerable<TreatmentPlanDto>> GetByStatusAsync(string status)
    {
        var treatmentPlans = await _repository.GetByStatusAsync(status);
        return _mapper.Map<IEnumerable<TreatmentPlanDto>>(treatmentPlans);
    }

    public async Task<TreatmentPlanDto> CreateAsync(CreateTreatmentPlanDto createDto)
    {
        var treatmentPlan = _mapper.Map<TreatmentPlan>(createDto);
        var created = await _repository.AddAsync(treatmentPlan);
        return _mapper.Map<TreatmentPlanDto>(created);
    }

    public async Task<TreatmentPlanDto> UpdateAsync(Guid id, UpdateTreatmentPlanDto updateDto)
    {
        var treatmentPlan = await _repository.GetByIdAsync(id);
        if (treatmentPlan == null)
        {
            throw new KeyNotFoundException($"Treatment plan with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, treatmentPlan);
        var updated = await _repository.UpdateAsync(treatmentPlan);
        return _mapper.Map<TreatmentPlanDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var treatmentPlan = await _repository.GetByIdAsync(id);
        if (treatmentPlan == null)
        {
            throw new KeyNotFoundException($"Treatment plan with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
