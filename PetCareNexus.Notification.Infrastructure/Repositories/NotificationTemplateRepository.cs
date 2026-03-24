// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Notification.Domain.Entities;
using PetCareNexus.Notification.Infrastructure.Data;

namespace PetCareNexus.Notification.Infrastructure.Repositories;

public class NotificationTemplateRepository : INotificationTemplateRepository
{
    private readonly NotificationDbContext _context;

    public NotificationTemplateRepository(NotificationDbContext context) => _context = context;

    public async Task<NotificationTemplate?> GetByIdAsync(Guid id) =>
        await _context.NotificationTemplates.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<NotificationTemplate>> GetAllAsync() =>
        await _context.NotificationTemplates.AsNoTracking().ToListAsync();

    public async Task<NotificationTemplate> AddAsync(NotificationTemplate entity)
    {
        await _context.NotificationTemplates.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<NotificationTemplate> UpdateAsync(NotificationTemplate entity)
    {
        _context.NotificationTemplates.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.NotificationTemplates.FindAsync(id);
        if (entity != null)
        {
            _context.NotificationTemplates.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
