// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for role business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Identity.Application.DTOs;
using PetCareNexus.Identity.Domain.Entities;
using PetCareNexus.Identity.Infrastructure.Repositories;

namespace PetCareNexus.Identity.Application.Services;

/// <summary>
/// Implementation of role business logic.
/// </summary>
public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;
    private readonly IMapper _mapper;

    public RoleService(IRoleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<RoleDto?> GetByIdAsync(Guid id)
    {
        var role = await _repository.GetByIdAsync(id);
        return role == null ? null : _mapper.Map<RoleDto>(role);
    }

    public async Task<RoleDto?> GetByNameAsync(string roleName)
    {
        var role = await _repository.GetByNameAsync(roleName);
        return role == null ? null : _mapper.Map<RoleDto>(role);
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync(bool activeOnly = false)
    {
        var roles = await _repository.GetAllAsync(activeOnly);
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto createDto)
    {
        if (await _repository.RoleExistsAsync(createDto.RoleName))
        {
            throw new InvalidOperationException($"A role with name '{createDto.RoleName}' already exists.");
        }

        var role = _mapper.Map<Role>(createDto);
        var created = await _repository.AddAsync(role);
        return _mapper.Map<RoleDto>(created);
    }

    public async Task<RoleDto> UpdateAsync(Guid id, UpdateRoleDto updateDto)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null)
        {
            throw new KeyNotFoundException($"Role with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, role);
        var updated = await _repository.UpdateAsync(role);
        return _mapper.Map<RoleDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
