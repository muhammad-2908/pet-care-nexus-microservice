// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Notification.Application.DTOs;
using PetCareNexus.Notification.Domain.Entities;
using PetCareNexus.Notification.Infrastructure.Repositories;

namespace PetCareNexus.Notification.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public NotificationService(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<NotificationDto>(entity);
    }

    public async Task<IEnumerable<NotificationDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<NotificationDto>>(entities);
    }

    public async Task<NotificationDto> CreateAsync(CreateNotificationDto createDto)
    {
        var entity = _mapper.Map<Notification>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<NotificationDto>(created);
    }

    public async Task<NotificationDto> UpdateAsync(Guid id, UpdateNotificationDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Notification with ID '{id}' not found.");
        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<NotificationDto>(updated);
    }

    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}
