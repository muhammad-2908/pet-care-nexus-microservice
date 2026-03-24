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

public class ReportParameterRepository : IReportParameterRepository
{
    private readonly ReportingDbContext _context;

    public ReportParameterRepository(ReportingDbContext context) => _context = context;

    public async Task<ReportParameter?> GetByIdAsync(Guid id) =>
        await _context.ReportParameters.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<ReportParameter>> GetAllAsync() =>
        await _context.ReportParameters.AsNoTracking().ToListAsync();

    public async Task<ReportParameter> AddAsync(ReportParameter entity)
    {
        await _context.ReportParameters.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ReportParameter> UpdateAsync(ReportParameter entity)
    {
        _context.ReportParameters.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.ReportParameters.FindAsync(id);
        if (entity != null)
        {
            _context.ReportParameters.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
