// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for role business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Identity.Application.DTOs;

namespace PetCareNexus.Identity.Application.Services;

/// <summary>
/// Interface defining business logic operations for roles.
/// </summary>
public interface IRoleService
{
    Task<RoleDto?> GetByIdAsync(Guid id);
    Task<RoleDto?> GetByNameAsync(string roleName);
    Task<IEnumerable<RoleDto>> GetAllAsync(bool activeOnly = false);
    Task<RoleDto> CreateAsync(CreateRoleDto createDto);
    Task<RoleDto> UpdateAsync(Guid id, UpdateRoleDto updateDto);
    Task DeleteAsync(Guid id);
}
