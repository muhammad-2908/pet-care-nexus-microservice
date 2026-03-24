// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for user business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Identity.Application.DTOs;

namespace PetCareNexus.Identity.Application.Services;

/// <summary>
/// Interface defining business logic operations for users.
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<UserDto?> GetByEmailAsync(string email);
    Task<IEnumerable<UserDto>> GetAllAsync(bool activeOnly = false);
    Task<UserDto> CreateAsync(CreateUserDto createDto);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateDto);
    Task DeleteAsync(Guid id);
    Task<UserDto> AssignRoleAsync(Guid userId, Guid roleId);
    Task RemoveRoleAsync(Guid userId, Guid roleId);
}
