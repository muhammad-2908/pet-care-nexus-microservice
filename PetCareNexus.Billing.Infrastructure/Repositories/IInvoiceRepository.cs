// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Invoice entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Billing.Domain.Entities;

namespace PetCareNexus.Billing.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for invoices.
/// </summary>
public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(Guid id, bool includeLineItems = true, bool includePayments = true);
    Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
    Task<IEnumerable<Invoice>> GetAllAsync();
    Task<IEnumerable<Invoice>> GetByOwnerIdAsync(Guid ownerId);
    Task<IEnumerable<Invoice>> GetByStatusAsync(string status);
    Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync();
    Task<Invoice> AddAsync(Invoice invoice);
    Task<Invoice> UpdateAsync(Invoice invoice);
    Task DeleteAsync(Guid id);
    Task<string> GenerateInvoiceNumberAsync();
}
