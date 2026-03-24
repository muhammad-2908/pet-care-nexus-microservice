// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for payment business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Billing.Application.DTOs;
using PetCareNexus.Billing.Domain.Entities;
using PetCareNexus.Billing.Infrastructure.Repositories;

namespace PetCareNexus.Billing.Application.Services;

/// <summary>
/// Implementation of payment business logic.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IMapper _mapper;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IInvoiceRepository invoiceRepository,
        IMapper mapper)
    {
        _paymentRepository = paymentRepository;
        _invoiceRepository = invoiceRepository;
        _mapper = mapper;
    }

    public async Task<PaymentDto?> GetByIdAsync(Guid id)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        return payment == null ? null : _mapper.Map<PaymentDto>(payment);
    }

    public async Task<IEnumerable<PaymentDto>> GetByInvoiceIdAsync(Guid invoiceId)
    {
        var payments = await _paymentRepository.GetByInvoiceIdAsync(invoiceId);
        return _mapper.Map<IEnumerable<PaymentDto>>(payments);
    }

    public async Task<PaymentDto> CreateAsync(CreatePaymentDto createDto)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(createDto.InvoiceId);
        if (invoice == null)
        {
            throw new KeyNotFoundException($"Invoice with ID '{createDto.InvoiceId}' not found.");
        }

        if (createDto.Amount > invoice.Balance)
        {
            throw new InvalidOperationException($"Payment amount ({createDto.Amount:C}) cannot exceed invoice balance ({invoice.Balance:C}).");
        }

        var payment = _mapper.Map<Payment>(createDto);
        payment.ReceiptNumber = await _paymentRepository.GenerateReceiptNumberAsync();
        
        var created = await _paymentRepository.AddAsync(payment);
        
        invoice.AmountPaid += payment.Amount;
        if (invoice.Balance == 0)
        {
            invoice.Status = "Paid";
        }
        await _invoiceRepository.UpdateAsync(invoice);

        return _mapper.Map<PaymentDto>(created);
    }
}
