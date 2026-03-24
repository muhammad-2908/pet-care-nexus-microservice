// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Notification.Application.DTOs;

namespace PetCareNexus.Notification.Application.Services;

public interface INotificationService
{
    Task<NotificationDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<NotificationDto>> GetAllAsync();
    Task<NotificationDto> CreateAsync(CreateNotificationDto createDto);
    Task<NotificationDto> UpdateAsync(Guid id, UpdateNotificationDto updateDto);
    Task DeleteAsync(Guid id);
}
