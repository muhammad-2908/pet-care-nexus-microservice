// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for veterinarian schedule business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Appointment.Application.DTOs;
using PetCareNexus.Appointment.Domain.Entities;
using PetCareNexus.Appointment.Infrastructure.Repositories;

namespace PetCareNexus.Appointment.Application.Services;

/// <summary>
/// Implementation of veterinarian schedule business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// It handles validation, mapping, and business rules for schedule operations.
/// </summary>
public class VeterinarianScheduleService : IVeterinarianScheduleService
{
    private readonly IVeterinarianScheduleRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Creates a new instance of the veterinarian schedule service.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="repository">Repository for data access</param>
    /// <param name="mapper">AutoMapper for object mapping</param>
    public VeterinarianScheduleService(IVeterinarianScheduleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Gets a single veterinarian schedule by ID and converts it to a DTO.
    /// </summary>
    public async Task<VeterinarianScheduleDto?> GetByIdAsync(Guid id)
    {
        var schedule = await _repository.GetByIdAsync(id);
        return schedule == null ? null : _mapper.Map<VeterinarianScheduleDto>(schedule);
    }

    /// <summary>
    /// Gets all veterinarian schedules and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<VeterinarianScheduleDto>> GetAllAsync(bool availableOnly = false)
    {
        var schedules = await _repository.GetAllAsync(availableOnly);
        return _mapper.Map<IEnumerable<VeterinarianScheduleDto>>(schedules);
    }

    /// <summary>
    /// Gets all schedules for a specific veterinarian and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<VeterinarianScheduleDto>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        var schedules = await _repository.GetByVeterinarianIdAsync(veterinarianId);
        return _mapper.Map<IEnumerable<VeterinarianScheduleDto>>(schedules);
    }

    /// <summary>
    /// Gets schedules for a specific day of the week and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<VeterinarianScheduleDto>> GetByDayOfWeekAsync(int dayOfWeek)
    {
        // Validate day of week
        if (dayOfWeek < 0 || dayOfWeek > 6)
        {
            throw new ArgumentException("Day of week must be between 0 (Sunday) and 6 (Saturday).", nameof(dayOfWeek));
        }

        var schedules = await _repository.GetByDayOfWeekAsync(dayOfWeek);
        return _mapper.Map<IEnumerable<VeterinarianScheduleDto>>(schedules);
    }

    /// <summary>
    /// Creates a new veterinarian schedule after validating it doesn't already exist.
    /// </summary>
    public async Task<VeterinarianScheduleDto> CreateAsync(CreateVeterinarianScheduleDto createDto)
    {
        // Validate day of week
        if (createDto.DayOfWeek < 0 || createDto.DayOfWeek > 6)
        {
            throw new ArgumentException("Day of week must be between 0 (Sunday) and 6 (Saturday).");
        }

        // Validate that end time is after start time
        if (createDto.EndTime <= createDto.StartTime)
        {
            throw new InvalidOperationException("End time must be after start time.");
        }

        // Check if schedule already exists for this veterinarian on this day
        var exists = await _repository.ExistsAsync(createDto.VeterinarianId, createDto.DayOfWeek);
        if (exists)
        {
            throw new InvalidOperationException(
                $"A schedule already exists for this veterinarian on this day of the week.");
        }

        // Map DTO to entity
        var schedule = _mapper.Map<VeterinarianSchedule>(createDto);

        // Set initial availability
        schedule.IsAvailable = true;

        // Save to database
        var created = await _repository.AddAsync(schedule);

        // Map back to DTO and return
        return _mapper.Map<VeterinarianScheduleDto>(created);
    }

    /// <summary>
    /// Updates an existing veterinarian schedule's information.
    /// Retrieves the current schedule, applies updates, and saves changes.
    /// </summary>
    public async Task<VeterinarianScheduleDto> UpdateAsync(Guid id, UpdateVeterinarianScheduleDto updateDto)
    {
        // Get existing schedule
        var schedule = await _repository.GetByIdAsync(id);
        if (schedule == null)
        {
            throw new KeyNotFoundException($"Veterinarian schedule with ID '{id}' not found.");
        }

        // Validate that end time is after start time
        if (updateDto.EndTime <= updateDto.StartTime)
        {
            throw new InvalidOperationException("End time must be after start time.");
        }

        // Map updated fields to entity
        _mapper.Map(updateDto, schedule);

        // Save changes
        var updated = await _repository.UpdateAsync(schedule);

        // Map back to DTO and return
        return _mapper.Map<VeterinarianScheduleDto>(updated);
    }

    /// <summary>
    /// Deletes a veterinarian schedule from the system.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        // Check if schedule exists before attempting to delete
        var schedule = await _repository.GetByIdAsync(id);
        if (schedule == null)
        {
            throw new KeyNotFoundException($"Veterinarian schedule with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
