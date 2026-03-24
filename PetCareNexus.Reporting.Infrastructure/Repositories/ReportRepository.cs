// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Reporting.Domain.Entities;
using PetCareNexus.Reporting.Infrastructure.Data;

namespace PetCareNexus.Reporting.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly ReportingDbContext _context;

    public ReportRepository(ReportingDbContext context) => _context = context;

    public async Task<Report?> GetByIdAsync(Guid id) =>
        await _context.Reports.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<Report>> GetAllAsync() =>
        await _context.Reports.AsNoTracking().ToListAsync();

    public async Task<Report> AddAsync(Report entity)
    {
        await _context.Reports.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Report> UpdateAsync(Report entity)
    {
        _context.Reports.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Reports.FindAsync(id);
        if (entity != null)
        {
            _context.Reports.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
