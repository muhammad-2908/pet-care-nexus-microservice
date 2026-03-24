// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for prescription business logic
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
/// Implementation of prescription business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// </summary>
public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _repository;
    private readonly IMapper _mapper;

    public PrescriptionService(IPrescriptionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PrescriptionDto?> GetByIdAsync(Guid id)
    {
        var prescription = await _repository.GetByIdAsync(id);
        return prescription == null ? null : _mapper.Map<PrescriptionDto>(prescription);
    }

    public async Task<IEnumerable<PrescriptionDto>> GetAllAsync()
    {
        var prescriptions = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<PrescriptionDto>>(prescriptions);
    }

    public async Task<IEnumerable<PrescriptionDto>> GetByExaminationIdAsync(Guid examinationId)
    {
        var prescriptions = await _repository.GetByExaminationIdAsync(examinationId);
        return _mapper.Map<IEnumerable<PrescriptionDto>>(prescriptions);
    }

    public async Task<IEnumerable<PrescriptionDto>> GetByStatusAsync(string status)
    {
        var prescriptions = await _repository.GetByStatusAsync(status);
        return _mapper.Map<IEnumerable<PrescriptionDto>>(prescriptions);
    }

    public async Task<PrescriptionDto> CreateAsync(CreatePrescriptionDto createDto)
    {
        var prescription = _mapper.Map<Prescription>(createDto);
        var created = await _repository.AddAsync(prescription);
        return _mapper.Map<PrescriptionDto>(created);
    }

    public async Task<PrescriptionDto> UpdateAsync(Guid id, UpdatePrescriptionDto updateDto)
    {
        var prescription = await _repository.GetByIdAsync(id);
        if (prescription == null)
        {
            throw new KeyNotFoundException($"Prescription with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, prescription);
        var updated = await _repository.UpdateAsync(prescription);
        return _mapper.Map<PrescriptionDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var prescription = await _repository.GetByIdAsync(id);
        if (prescription == null)
        {
            throw new KeyNotFoundException($"Prescription with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
