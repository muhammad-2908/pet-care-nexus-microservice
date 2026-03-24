// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for supply business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Inventory.Application.DTOs;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Repositories;

namespace PetCareNexus.Inventory.Application.Services;

public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _repository;
    private readonly IMapper _mapper;

    public SupplyService(ISupplyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SupplyDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<SupplyDto>(entity);
    }

    public async Task<IEnumerable<SupplyDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<SupplyDto>>(entities);
    }

    public async Task<SupplyDto> CreateAsync(CreateSupplyDto createDto)
    {
        var entity = _mapper.Map<Supply>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<SupplyDto>(created);
    }

    public async Task<SupplyDto> UpdateAsync(Guid id, UpdateSupplyDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Supply with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<SupplyDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
