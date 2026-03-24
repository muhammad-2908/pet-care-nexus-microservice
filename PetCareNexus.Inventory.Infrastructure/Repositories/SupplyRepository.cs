// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Supply entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Data;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public class SupplyRepository : ISupplyRepository
{
    private readonly InventoryDbContext _context;

    public SupplyRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Supply?> GetByIdAsync(Guid id)
    {
        return await _context.Supplies
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Supply>> GetAllAsync()
    {
        return await _context.Supplies
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Supply> AddAsync(Supply entity)
    {
        await _context.Supplies.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Supply> UpdateAsync(Supply entity)
    {
        _context.Supplies.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Supplies.FindAsync(id);
        if (entity != null)
        {
            _context.Supplies.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
