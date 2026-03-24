// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for pet allergy business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Pet.Application.DTOs;
using PetCareNexus.Pet.Domain.Entities;
using PetCareNexus.Pet.Infrastructure.Repositories;

namespace PetCareNexus.Pet.Application.Services;

public class PetAllergyService : IPetAllergyService
{
    private readonly IPetAllergyRepository _repository;
    private readonly IMapper _mapper;

    public PetAllergyService(IPetAllergyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PetAllergyDto?> GetByIdAsync(Guid id)
    {
        var allergy = await _repository.GetByIdAsync(id);
        return allergy == null ? null : _mapper.Map<PetAllergyDto>(allergy);
    }

    public async Task<IEnumerable<PetAllergyDto>> GetAllAsync()
    {
        var allergies = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<PetAllergyDto>>(allergies);
    }

    public async Task<IEnumerable<PetAllergyDto>> GetByPetIdAsync(Guid petId)
    {
        var allergies = await _repository.GetByPetIdAsync(petId);
        return _mapper.Map<IEnumerable<PetAllergyDto>>(allergies);
    }

    public async Task<PetAllergyDto> CreateAsync(CreatePetAllergyDto createDto)
    {
        var allergy = _mapper.Map<PetAllergy>(createDto);
        var created = await _repository.AddAsync(allergy);
        return _mapper.Map<PetAllergyDto>(created);
    }

    public async Task<PetAllergyDto> UpdateAsync(Guid id, UpdatePetAllergyDto updateDto)
    {
        var allergy = await _repository.GetByIdAsync(id);
        if (allergy == null)
        {
            throw new KeyNotFoundException($"Pet allergy with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, allergy);
        var updated = await _repository.UpdateAsync(allergy);
        return _mapper.Map<PetAllergyDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var allergy = await _repository.GetByIdAsync(id);
        if (allergy == null)
        {
            throw new KeyNotFoundException($"Pet allergy with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
