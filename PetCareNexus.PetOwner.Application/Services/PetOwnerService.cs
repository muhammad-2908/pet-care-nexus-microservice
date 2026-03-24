// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for pet owner business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.PetOwner.Application.DTOs;
using PetCareNexus.PetOwner.Infrastructure.Repositories;

namespace PetCareNexus.PetOwner.Application.Services;

/// <summary>
/// Implementation of pet owner business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// It handles validation, mapping, and business rules for pet owner operations.
/// </summary>
public class PetOwnerService : IPetOwnerService
{
    private readonly IPetOwnerRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Creates a new instance of the pet owner service.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="repository">Repository for data access</param>
    /// <param name="mapper">AutoMapper for object mapping</param>
    public PetOwnerService(IPetOwnerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Gets a single pet owner by ID and converts it to a DTO.
    /// </summary>
    public async Task<PetOwnerDto?> GetByIdAsync(Guid id)
    {
        var petOwner = await _repository.GetByIdAsync(id);
        return petOwner == null ? null : _mapper.Map<PetOwnerDto>(petOwner);
    }

    /// <summary>
    /// Gets all pet owners and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<PetOwnerDto>> GetAllAsync(bool activeOnly = false)
    {
        var petOwners = await _repository.GetAllAsync(activeOnly);
        return _mapper.Map<IEnumerable<PetOwnerDto>>(petOwners);
    }

    /// <summary>
    /// Searches for pet owners and converts results to DTOs.
    /// </summary>
    public async Task<IEnumerable<PetOwnerDto>> SearchAsync(string searchTerm)
    {
        var petOwners = await _repository.SearchAsync(searchTerm);
        return _mapper.Map<IEnumerable<PetOwnerDto>>(petOwners);
    }

    /// <summary>
    /// Creates a new pet owner after validating that the email doesn't already exist.
    /// </summary>
    public async Task<PetOwnerDto> CreateAsync(CreatePetOwnerDto createDto)
    {
        // Check if email already exists
        if (await _repository.EmailExistsAsync(createDto.Email))
        {
            throw new InvalidOperationException($"A pet owner with email '{createDto.Email}' already exists.");
        }

        // Map DTO to entity
        var petOwner = _mapper.Map<Domain.Entities.PetOwner>(createDto);

        // Save to database
        var created = await _repository.AddAsync(petOwner);

        // Map back to DTO and return
        return _mapper.Map<PetOwnerDto>(created);
    }

    /// <summary>
    /// Updates an existing pet owner's information.
    /// Retrieves the current owner, applies updates, and saves changes.
    /// </summary>
    public async Task<PetOwnerDto> UpdateAsync(Guid id, UpdatePetOwnerDto updateDto)
    {
        // Get existing pet owner
        var petOwner = await _repository.GetByIdAsync(id);
        if (petOwner == null)
        {
            throw new KeyNotFoundException($"Pet owner with ID '{id}' not found.");
        }

        // Map updated fields to entity
        _mapper.Map(updateDto, petOwner);

        // Save changes
        var updated = await _repository.UpdateAsync(petOwner);

        // Map back to DTO and return
        return _mapper.Map<PetOwnerDto>(updated);
    }

    /// <summary>
    /// Deletes a pet owner from the system.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        // Check if owner exists before attempting to delete
        var petOwner = await _repository.GetByIdAsync(id);
        if (petOwner == null)
        {
            throw new KeyNotFoundException($"Pet owner with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
