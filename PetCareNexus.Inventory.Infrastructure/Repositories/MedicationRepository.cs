// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Medication entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Inventory.Domain.Entities;
using PetCareNexus.Inventory.Infrastructure.Data;

namespace PetCareNexus.Inventory.Infrastructure.Repositories;

public class MedicationRepository : IMedicationRepository
{
    private readonly InventoryDbContext _context;

    public MedicationRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Medication?> GetByIdAsync(Guid id)
    {
        return await _context.Medications
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Medication>> GetAllAsync()
    {
        return await _context.Medications
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Medication> AddAsync(Medication entity)
    {
        await _context.Medications.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Medication> UpdateAsync(Medication entity)
    {
        _context.Medications.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Medications.FindAsync(id);
        if (entity != null)
        {
            _context.Medications.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
