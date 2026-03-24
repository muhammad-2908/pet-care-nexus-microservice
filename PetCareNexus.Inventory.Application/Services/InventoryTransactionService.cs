// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for inventorytransaction business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Inventory.Application.DTOs;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Repositories;

namespace PetCareNexus.Inventory.Application.Services;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly IInventoryTransactionRepository _repository;
    private readonly IMapper _mapper;

    public InventoryTransactionService(IInventoryTransactionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<InventoryTransactionDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<InventoryTransactionDto>(entity);
    }

    public async Task<IEnumerable<InventoryTransactionDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<InventoryTransactionDto>>(entities);
    }

    public async Task<InventoryTransactionDto> CreateAsync(CreateInventoryTransactionDto createDto)
    {
        var entity = _mapper.Map<InventoryTransaction>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<InventoryTransactionDto>(created);
    }

    public async Task<InventoryTransactionDto> UpdateAsync(Guid id, UpdateInventoryTransactionDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"InventoryTransaction with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<InventoryTransactionDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
