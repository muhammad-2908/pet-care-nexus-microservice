// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service implementation for invoice business logic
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
/// Implementation of invoice business logic.
/// </summary>
public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repository;
    private readonly IMapper _mapper;

    public InvoiceService(IInvoiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<InvoiceDto?> GetByIdAsync(Guid id)
    {
        var invoice = await _repository.GetByIdAsync(id);
        return invoice == null ? null : _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<InvoiceDto?> GetByInvoiceNumberAsync(string invoiceNumber)
    {
        var invoice = await _repository.GetByInvoiceNumberAsync(invoiceNumber);
        return invoice == null ? null : _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<IEnumerable<InvoiceDto>> GetAllAsync()
    {
        var invoices = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
    }

    public async Task<IEnumerable<InvoiceDto>> GetByOwnerIdAsync(Guid ownerId)
    {
        var invoices = await _repository.GetByOwnerIdAsync(ownerId);
        return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
    }

    public async Task<IEnumerable<InvoiceDto>> GetByStatusAsync(string status)
    {
        var invoices = await _repository.GetByStatusAsync(status);
        return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
    }

    public async Task<IEnumerable<InvoiceDto>> GetOverdueInvoicesAsync()
    {
        var invoices = await _repository.GetOverdueInvoicesAsync();
        return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
    }

    public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto createDto)
    {
        var invoice = _mapper.Map<Invoice>(createDto);
        
        invoice.InvoiceNumber = await _repository.GenerateInvoiceNumberAsync();
        
        foreach (var lineItemDto in createDto.LineItems)
        {
            var lineItem = _mapper.Map<InvoiceLineItem>(lineItemDto);
            lineItem.TotalPrice = lineItem.Quantity * lineItem.UnitPrice;
            invoice.LineItems.Add(lineItem);
        }
        
        invoice.SubTotal = invoice.LineItems.Sum(li => li.TotalPrice);
        var taxableAmount = invoice.LineItems.Where(li => li.IsTaxable).Sum(li => li.TotalPrice);
        invoice.TaxAmount = taxableAmount * createDto.TaxRate;
        invoice.TotalAmount = invoice.SubTotal + invoice.TaxAmount;
        invoice.AmountPaid = 0;

        var created = await _repository.AddAsync(invoice);
        return _mapper.Map<InvoiceDto>(created);
    }

    public async Task<InvoiceDto> UpdateAsync(Guid id, UpdateInvoiceDto updateDto)
    {
        var invoice = await _repository.GetByIdAsync(id);
        if (invoice == null)
        {
            throw new KeyNotFoundException($"Invoice with ID '{id}' not found.");
        }

        _mapper.Map(updateDto, invoice);
        var updated = await _repository.UpdateAsync(invoice);
        return _mapper.Map<InvoiceDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<InvoiceDto> RecalculateTotalsAsync(Guid id)
    {
        var invoice = await _repository.GetByIdAsync(id);
        if (invoice == null)
        {
            throw new KeyNotFoundException($"Invoice with ID '{id}' not found.");
        }

        invoice.SubTotal = invoice.LineItems.Sum(li => li.TotalPrice);
        var taxableAmount = invoice.LineItems.Where(li => li.IsTaxable).Sum(li => li.TotalPrice);
        invoice.TaxAmount = taxableAmount * 0.0825m;
        invoice.TotalAmount = invoice.SubTotal + invoice.TaxAmount;

        var updated = await _repository.UpdateAsync(invoice);
        return _mapper.Map<InvoiceDto>(updated);
    }
}
