using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            try
            {
                var payment = await _context.Payment.AsNoTracking().OrderByDescending(p => p.CreatedAt).ToListAsync();
                return payment;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            try
            {
                var paymentCreated = await _context.Payment.AddAsync(payment);
                await _context.SaveChangesAsync();

                return paymentCreated.Entity;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Payment created: {ex}");
                throw;
            }
        }
    }
}
