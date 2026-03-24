// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for user business logic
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
/// Implementation of user business logic.
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public UserService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(id);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto?> GetByEmailAsync(string email)
    {
        var user = await _userRepository.GetByEmailWithRolesAsync(email);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync(bool activeOnly = false)
    {
        var users = await _userRepository.GetAllWithRolesAsync(activeOnly);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createDto)
    {
        if (await _userRepository.EmailExistsAsync(createDto.Email))
        {
            throw new InvalidOperationException($"A user with email '{createDto.Email}' already exists.");
        }

        var user = _mapper.Map<User>(createDto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password);

        var created = await _userRepository.AddAsync(user);

        if (createDto.RoleIds.Any())
        {
            foreach (var roleId in createDto.RoleIds)
            {
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role != null)
                {
                    await _userRepository.AssignRoleAsync(created.Id, roleId);
                }
            }
        }

        return _mapper.Map<UserDto>(await _userRepository.GetByIdWithRolesAsync(created.Id));
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, user);
        var updated = await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserDto>(await _userRepository.GetByIdWithRolesAsync(updated.Id));
    }

    public async Task DeleteAsync(Guid id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task<UserDto> AssignRoleAsync(Guid userId, Guid roleId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID '{userId}' not found.");
        }

        var role = await _roleRepository.GetByIdAsync(roleId);
        if (role == null)
        {
            throw new KeyNotFoundException($"Role with ID '{roleId}' not found.");
        }

        await _userRepository.AssignRoleAsync(userId, roleId);
        return _mapper.Map<UserDto>(await _userRepository.GetByIdWithRolesAsync(userId));
    }

    public async Task RemoveRoleAsync(Guid userId, Guid roleId)
    {
        await _userRepository.RemoveRoleAsync(userId, roleId);
    }
}
