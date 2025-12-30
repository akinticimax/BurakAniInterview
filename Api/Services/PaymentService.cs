using Api.Data;
using Api.Models;
using Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class PaymentService
{
    private PaymentDbContext _context;
    private readonly IExternalPaymentService _externalPaymentService;

    public PaymentService(IExternalPaymentService externalPaymentService)
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase("PaymentDb")
            .Options;

        _context = new PaymentDbContext(options);

        _externalPaymentService = externalPaymentService;
    }

    public async Task<Payment> CreatePaymentAsync(int orderId, decimal amount)
    {        
        var transactionId = await _externalPaymentService.ProcessPaymentAsync(amount, "4111111111111111");

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = amount,
            Status = 1,
            TransactionId = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow,
            CardNumber = "4111111111111111"
        };

        payment.MaskSensitiveData();

        await _context.Payments.AddAsync(payment);

        await _context.SaveChangesAsync();

        return payment;
    }

    public async Task<bool> UpdatePaymentStatusAsync(int paymentId, int newStatus)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        
        payment.Status = newStatus;
        payment.ProcessedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<List<Payment>> GetPaymentsByStatus(int status)
    {
        var payments = await _context.Payments
            .Where(p => p.Status == status)
            .ToListAsync();
        
        return payments;
    }
}

