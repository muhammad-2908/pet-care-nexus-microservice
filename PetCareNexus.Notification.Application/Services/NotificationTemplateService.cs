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

public class NotificationTemplateService : INotificationTemplateService
{
    private readonly INotificationTemplateRepository _repository;
    private readonly IMapper _mapper;

    public NotificationTemplateService(INotificationTemplateRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationTemplateDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<NotificationTemplateDto>(entity);
    }

    public async Task<IEnumerable<NotificationTemplateDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<NotificationTemplateDto>>(entities);
    }

    public async Task<NotificationTemplateDto> CreateAsync(CreateNotificationTemplateDto createDto)
    {
        var entity = _mapper.Map<NotificationTemplate>(createDto);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<NotificationTemplateDto>(created);
    }

    public async Task<NotificationTemplateDto> UpdateAsync(Guid id, UpdateNotificationTemplateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"NotificationTemplate with ID '{id}' not found.");
        _mapper.Map(updateDto, entity);
        var updated = await _repository.UpdateAsync(entity);
        return _mapper.Map<NotificationTemplateDto>(updated);
    }

    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}
