// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Notification.Domain.Entities;

namespace PetCareNexus.Notification.Infrastructure.Repositories;

public interface INotificationTemplateRepository
{
    Task<NotificationTemplate?> GetByIdAsync(Guid id);
    Task<IEnumerable<NotificationTemplate>> GetAllAsync();
    Task<NotificationTemplate> AddAsync(NotificationTemplate entity);
    Task<NotificationTemplate> UpdateAsync(NotificationTemplate entity);
    Task DeleteAsync(Guid id);
}
