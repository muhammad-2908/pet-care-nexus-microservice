// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for Payment entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Billing.Domain.Entities;

namespace PetCareNexus.Billing.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for payments.
/// </summary>
public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id);
    Task<IEnumerable<Payment>> GetByInvoiceIdAsync(Guid invoiceId);
    Task<Payment> AddAsync(Payment payment);
    Task<string> GenerateReceiptNumberAsync();
}
