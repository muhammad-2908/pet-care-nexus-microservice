// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Notification.Application.DTOs;

namespace PetCareNexus.Notification.Application.Services;

public interface INotificationTemplateService
{
    Task<NotificationTemplateDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<NotificationTemplateDto>> GetAllAsync();
    Task<NotificationTemplateDto> CreateAsync(CreateNotificationTemplateDto createDto);
    Task<NotificationTemplateDto> UpdateAsync(Guid id, UpdateNotificationTemplateDto updateDto);
    Task DeleteAsync(Guid id);
}
