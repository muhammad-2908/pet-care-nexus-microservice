// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for medication business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Inventory.Application.DTOs;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Repositories;

namespace PetCareNexus.Inventory.Application.Services;

public class MedicationService : IMedicationService
{
    private readonly IMedicationRepository _repository;
    private readonly IMapper _mapper;

    public MedicationService(IMedicationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<MedicationDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<MedicationDto>(entity);
    }

    public async Task<IEnumerable<MedicationDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<MedicationDto>>(entities);
    }

    public async Task<MedicationDto> CreateAsync(CreateMedicationDto createDto)
    {
        var entity = _mapper.Map<Medication>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<MedicationDto>(created);
    }

    public async Task<MedicationDto> UpdateAsync(Guid id, UpdateMedicationDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Medication with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<MedicationDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
