// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for examination business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Domain.Entities;
using PetCareNexus.MedicalRecords.Infrastructure.Repositories;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Implementation of examination business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// It handles validation, mapping, and business rules for examination operations.
/// </summary>
public class ExaminationService : IExaminationService
{
    private readonly IExaminationRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Creates a new instance of the examination service.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="repository">Repository for data access</param>
    /// <param name="mapper">AutoMapper for object mapping</param>
    public ExaminationService(IExaminationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Gets a single examination by ID and converts it to a DTO.
    /// </summary>
    public async Task<ExaminationDto?> GetByIdAsync(Guid id)
    {
        var examination = await _repository.GetByIdAsync(id);
        return examination == null ? null : _mapper.Map<ExaminationDto>(examination);
    }

    /// <summary>
    /// Gets all examinations and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<ExaminationDto>> GetAllAsync()
    {
        var examinations = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ExaminationDto>>(examinations);
    }

    /// <summary>
    /// Gets all examinations for a specific pet.
    /// </summary>
    public async Task<IEnumerable<ExaminationDto>> GetByPetIdAsync(Guid petId)
    {
        var examinations = await _repository.GetByPetIdAsync(petId);
        return _mapper.Map<IEnumerable<ExaminationDto>>(examinations);
    }

    /// <summary>
    /// Gets all examinations performed by a specific veterinarian.
    /// </summary>
    public async Task<IEnumerable<ExaminationDto>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        var examinations = await _repository.GetByVeterinarianIdAsync(veterinarianId);
        return _mapper.Map<IEnumerable<ExaminationDto>>(examinations);
    }

    /// <summary>
    /// Gets the examination for a specific appointment.
    /// </summary>
    public async Task<ExaminationDto?> GetByAppointmentIdAsync(Guid appointmentId)
    {
        var examination = await _repository.GetByAppointmentIdAsync(appointmentId);
        return examination == null ? null : _mapper.Map<ExaminationDto>(examination);
    }

    /// <summary>
    /// Creates a new examination.
    /// </summary>
    public async Task<ExaminationDto> CreateAsync(CreateExaminationDto createDto)
    {
        // Map DTO to entity
        var examination = _mapper.Map<Examination>(createDto);

        // Save to database
        var created = await _repository.AddAsync(examination);

        // Map back to DTO and return
        return _mapper.Map<ExaminationDto>(created);
    }

    /// <summary>
    /// Updates an existing examination's information.
    /// Retrieves the current examination, applies updates, and saves changes.
    /// </summary>
    public async Task<ExaminationDto> UpdateAsync(Guid id, UpdateExaminationDto updateDto)
    {
        // Get existing examination
        var examination = await _repository.GetByIdAsync(id);
        if (examination == null)
        {
            throw new KeyNotFoundException($"Examination with ID '{id}' not found.");
        }

        // Map updated fields to entity
        _mapper.Map(updateDto, examination);

        // Save changes
        var updated = await _repository.UpdateAsync(examination);

        // Map back to DTO and return
        return _mapper.Map<ExaminationDto>(updated);
    }

    /// <summary>
    /// Deletes an examination from the system.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        // Check if examination exists before attempting to delete
        var examination = await _repository.GetByIdAsync(id);
        if (examination == null)
        {
            throw new KeyNotFoundException($"Examination with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
