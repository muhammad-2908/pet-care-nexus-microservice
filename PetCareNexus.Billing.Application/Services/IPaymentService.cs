// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for payment business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Billing.Application.DTOs;

namespace PetCareNexus.Billing.Application.Services;

/// <summary>
/// Interface defining business logic operations for payments.
/// </summary>
public interface IPaymentService
{
    Task<PaymentDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PaymentDto>> GetByInvoiceIdAsync(Guid invoiceId);
    Task<PaymentDto> CreateAsync(CreatePaymentDto createDto);
}
