// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for pet business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Pet.Application.DTOs;
using PetCareNexus.Pet.Infrastructure.Repositories;

namespace PetCareNexus.Pet.Application.Services;

/// <summary>
/// Implementation of pet business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// It handles validation, mapping, and business rules for pet operations.
/// </summary>
public class PetService : IPetService
{
    private readonly IPetRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Creates a new instance of the pet service.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="repository">Repository for data access</param>
    /// <param name="mapper">AutoMapper for object mapping</param>
    public PetService(IPetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Gets a single pet by ID and converts it to a DTO.
    /// </summary>
    public async Task<PetDto?> GetByIdAsync(Guid id, bool includeRelated = false)
    {
        var pet = await _repository.GetByIdAsync(id, includeRelated);
        return pet == null ? null : _mapper.Map<PetDto>(pet);
    }

    /// <summary>
    /// Gets all pets and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<PetDto>> GetAllAsync(bool activeOnly = false)
    {
        var pets = await _repository.GetAllAsync(activeOnly);
        return _mapper.Map<IEnumerable<PetDto>>(pets);
    }

    /// <summary>
    /// Gets all pets for a specific owner and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<PetDto>> GetByOwnerIdAsync(Guid ownerId, bool activeOnly = true)
    {
        var pets = await _repository.GetByOwnerIdAsync(ownerId, activeOnly);
        return _mapper.Map<IEnumerable<PetDto>>(pets);
    }

    /// <summary>
    /// Searches for pets and converts results to DTOs.
    /// </summary>
    public async Task<IEnumerable<PetDto>> SearchAsync(string searchTerm)
    {
        var pets = await _repository.SearchAsync(searchTerm);
        return _mapper.Map<IEnumerable<PetDto>>(pets);
    }

    /// <summary>
    /// Creates a new pet after validating that the microchip doesn't already exist.
    /// </summary>
    public async Task<PetDto> CreateAsync(CreatePetDto createDto)
    {
        // Check if microchip already exists (if provided)
        if (!string.IsNullOrWhiteSpace(createDto.MicrochipNumber))
        {
            if (await _repository.MicrochipExistsAsync(createDto.MicrochipNumber))
            {
                throw new InvalidOperationException($"A pet with microchip '{createDto.MicrochipNumber}' already exists.");
            }
        }

        // Map DTO to entity
        var pet = _mapper.Map<Domain.Entities.Pet>(createDto);

        // Save to database
        var created = await _repository.AddAsync(pet);

        // Map back to DTO and return
        return _mapper.Map<PetDto>(created);
    }

    /// <summary>
    /// Updates an existing pet's information.
    /// Retrieves the current pet, applies updates, and saves changes.
    /// </summary>
    public async Task<PetDto> UpdateAsync(Guid id, UpdatePetDto updateDto)
    {
        // Get existing pet
        var pet = await _repository.GetByIdAsync(id);
        if (pet == null)
        {
            throw new KeyNotFoundException($"Pet with ID '{id}' not found.");
        }

        // Check if microchip is being changed and if new microchip exists
        if (!string.IsNullOrWhiteSpace(updateDto.MicrochipNumber) &&
            updateDto.MicrochipNumber != pet.MicrochipNumber)
        {
            if (await _repository.MicrochipExistsAsync(updateDto.MicrochipNumber, id))
            {
                throw new InvalidOperationException($"A pet with microchip '{updateDto.MicrochipNumber}' already exists.");
            }
        }

        // Map updated fields to entity
        _mapper.Map(updateDto, pet);

        // Save changes
        var updated = await _repository.UpdateAsync(pet);

        // Map back to DTO and return
        return _mapper.Map<PetDto>(updated);
    }

    /// <summary>
    /// Deletes a pet from the system.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        // Check if pet exists before attempting to delete
        var pet = await _repository.GetByIdAsync(id);
        if (pet == null)
        {
            throw new KeyNotFoundException($"Pet with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
