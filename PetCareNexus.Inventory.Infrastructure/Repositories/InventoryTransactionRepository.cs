// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for InventoryTransaction entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Data;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly InventoryDbContext _context;

    public InventoryTransactionRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryTransaction?> GetByIdAsync(Guid id)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<InventoryTransaction>> GetAllAsync()
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<InventoryTransaction> AddAsync(InventoryTransaction entity)
    {
        await _context.InventoryTransactions.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<InventoryTransaction> UpdateAsync(InventoryTransaction entity)
    {
        _context.InventoryTransactions.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.InventoryTransactions.FindAsync(id);
        if (entity != null)
        {
            _context.InventoryTransactions.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
