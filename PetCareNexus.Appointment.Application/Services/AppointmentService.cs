// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for appointment business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Appointment.Application.DTOs;
using PetCareNexus.Appointment.Infrastructure.Repositories;

namespace PetCareNexus.Appointment.Application.Services;

/// <summary>
/// Implementation of appointment business logic.
/// This class coordinates between the repository (data access) and the API controllers.
/// It handles validation, mapping, and business rules for appointment operations.
/// </summary>
public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Creates a new instance of the appointment service.
    /// Dependencies are injected by the dependency injection system.
    /// </summary>
    /// <param name="repository">Repository for data access</param>
    /// <param name="mapper">AutoMapper for object mapping</param>
    public AppointmentService(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Gets a single appointment by ID and converts it to a DTO.
    /// </summary>
    public async Task<AppointmentDto?> GetByIdAsync(Guid id)
    {
        var appointment = await _repository.GetByIdAsync(id);
        return appointment == null ? null : _mapper.Map<AppointmentDto>(appointment);
    }

    /// <summary>
    /// Gets all appointments and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetAllAsync(string? status = null)
    {
        var appointments = await _repository.GetAllAsync(status);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific pet and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetByPetIdAsync(Guid petId)
    {
        var appointments = await _repository.GetByPetIdAsync(petId);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific owner and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetByOwnerIdAsync(Guid ownerId)
    {
        var appointments = await _repository.GetByOwnerIdAsync(ownerId);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific veterinarian and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetByVeterinarianIdAsync(Guid veterinarianId)
    {
        var appointments = await _repository.GetByVeterinarianIdAsync(veterinarianId);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Gets appointments for a specific date and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetByDateAsync(DateTime date)
    {
        var appointments = await _repository.GetByDateAsync(date);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Gets appointments within a date range and converts them to DTOs.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var appointments = await _repository.GetByDateRangeAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    /// <summary>
    /// Creates a new appointment after validating there are no scheduling conflicts.
    /// </summary>
    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto createDto)
    {
        // Check for scheduling conflicts
        var hasConflict = await _repository.HasConflictAsync(
            createDto.VeterinarianId,
            createDto.AppointmentDate,
            createDto.StartTime,
            createDto.EndTime);

        if (hasConflict)
        {
            throw new InvalidOperationException(
                $"The veterinarian already has an appointment during this time slot.");
        }

        // Validate that end time is after start time
        if (createDto.EndTime <= createDto.StartTime)
        {
            throw new InvalidOperationException("End time must be after start time.");
        }

        // Map DTO to entity
        var appointment = _mapper.Map<Domain.Entities.Appointment>(createDto);

        // Set initial status
        appointment.Status = "Scheduled";

        // Save to database
        var created = await _repository.AddAsync(appointment);

        // Map back to DTO and return
        return _mapper.Map<AppointmentDto>(created);
    }

    /// <summary>
    /// Updates an existing appointment's information.
    /// Retrieves the current appointment, applies updates, and saves changes.
    /// </summary>
    public async Task<AppointmentDto> UpdateAsync(Guid id, UpdateAppointmentDto updateDto)
    {
        // Get existing appointment
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new KeyNotFoundException($"Appointment with ID '{id}' not found.");
        }

        // Validate that end time is after start time
        if (updateDto.EndTime <= updateDto.StartTime)
        {
            throw new InvalidOperationException("End time must be after start time.");
        }

        // Check for scheduling conflicts (exclude current appointment)
        var hasConflict = await _repository.HasConflictAsync(
            appointment.VeterinarianId,
            updateDto.AppointmentDate,
            updateDto.StartTime,
            updateDto.EndTime,
            id);

        if (hasConflict)
        {
            throw new InvalidOperationException(
                $"The veterinarian already has another appointment during this time slot.");
        }

        // Map updated fields to entity
        _mapper.Map(updateDto, appointment);

        // Save changes
        var updated = await _repository.UpdateAsync(appointment);

        // Map back to DTO and return
        return _mapper.Map<AppointmentDto>(updated);
    }

    /// <summary>
    /// Deletes an appointment from the system.
    /// </summary>
    public async Task DeleteAsync(Guid id)
    {
        // Check if appointment exists before attempting to delete
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new KeyNotFoundException($"Appointment with ID '{id}' not found.");
        }

        await _repository.DeleteAsync(id);
    }
}
