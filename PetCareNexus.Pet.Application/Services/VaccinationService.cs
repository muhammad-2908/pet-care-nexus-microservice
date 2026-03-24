// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for vaccination business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Pet.Application.DTOs;
using PetCareNexus.Pet.Domain.Entities;
using PetCareNexus.Pet.Infrastructure.Repositories;

namespace PetCareNexus.Pet.Application.Services;

public class VaccinationService : IVaccinationService
{
    private readonly IVaccinationRepository _repository;
    private readonly IMapper _mapper;

    public VaccinationService(IVaccinationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<VaccinationDto?> GetByIdAsync(Guid id)
    {
        var vaccination = await _repository.GetByIdAsync(id);
        return vaccination == null ? null : _mapper.Map<VaccinationDto>(vaccination);
    }

    public async Task<IEnumerable<VaccinationDto>> GetAllAsync()
    {
        var vaccinations = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<VaccinationDto>>(vaccinations);
    }

    public async Task<IEnumerable<VaccinationDto>> GetByPetIdAsync(Guid petId)
    {
        var vaccinations = await _repository.GetByPetIdAsync(petId);
        return _mapper.Map<IEnumerable<VaccinationDto>>(vaccinations);
    }

    public async Task<IEnumerable<VaccinationDto>> GetDueVaccinationsAsync(DateTime? asOfDate = null)
    {
        var vaccinations = await _repository.GetDueVaccinationsAsync(asOfDate);
        return _mapper.Map<IEnumerable<VaccinationDto>>(vaccinations);
    }

    public async Task<VaccinationDto> CreateAsync(CreateVaccinationDto createDto)
    {
        var vaccination = _mapper.Map<Vaccination>(createDto);
        var created = await _repository.AddAsync(vaccination);
        return _mapper.Map<VaccinationDto>(created);
    }

    public async Task<VaccinationDto> UpdateAsync(Guid id, UpdateVaccinationDto updateDto)
    {
        var vaccination = await _repository.GetByIdAsync(id);
        if (vaccination == null)
        {
            throw new KeyNotFoundException($"Vaccination with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, vaccination);
        var updated = await _repository.UpdateAsync(vaccination);
        return _mapper.Map<VaccinationDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var vaccination = await _repository.GetByIdAsync(id);
        if (vaccination == null)
        {
            throw new KeyNotFoundException($"Vaccination with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
