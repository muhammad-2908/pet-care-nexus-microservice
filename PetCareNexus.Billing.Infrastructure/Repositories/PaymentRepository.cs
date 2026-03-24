// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository implementation for Payment entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using PetCareNexus.Billing.Domain.Entities;
using PetCareNexus.Billing.Infrastructure.Data;

namespace PetCareNexus.Billing.Infrastructure.Repositories;

/// <summary>
/// Implementation of payment data access operations.
/// </summary>
public class PaymentRepository : IPaymentRepository
{
    private readonly BillingDbContext _context;

    public PaymentRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(Guid id)
    {
        return await _context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Payment>> GetByInvoiceIdAsync(Guid invoiceId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(p => p.InvoiceId == invoiceId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<string> GenerateReceiptNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var lastPayment = await _context.Payments
            .Where(p => p.ReceiptNumber != null && p.ReceiptNumber.StartsWith($"RCT-{year}-"))
            .OrderByDescending(p => p.ReceiptNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastPayment != null && lastPayment.ReceiptNumber != null)
        {
            var parts = lastPayment.ReceiptNumber.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"RCT-{year}-{nextNumber:D6}";
    }
}
