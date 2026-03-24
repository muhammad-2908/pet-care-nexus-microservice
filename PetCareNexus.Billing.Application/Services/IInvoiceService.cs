// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for invoice business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Billing.Application.DTOs;

namespace PetCareNexus.Billing.Application.Services;

/// <summary>
/// Interface defining business logic operations for invoices.
/// </summary>
public interface IInvoiceService
{
    Task<InvoiceDto?> GetByIdAsync(Guid id);
    Task<InvoiceDto?> GetByInvoiceNumberAsync(string invoiceNumber);
    Task<IEnumerable<InvoiceDto>> GetAllAsync();
    Task<IEnumerable<InvoiceDto>> GetByOwnerIdAsync(Guid ownerId);
    Task<IEnumerable<InvoiceDto>> GetByStatusAsync(string status);
    Task<IEnumerable<InvoiceDto>> GetOverdueInvoicesAsync();
    Task<InvoiceDto> CreateAsync(CreateInvoiceDto createDto);
    Task<InvoiceDto> UpdateAsync(Guid id, UpdateInvoiceDto updateDto);
    Task DeleteAsync(Guid id);
    Task<InvoiceDto> RecalculateTotalsAsync(Guid id);
}
