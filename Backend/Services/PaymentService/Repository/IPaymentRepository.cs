using PaymentService.Models;

namespace PaymentService.Repository
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        //Task<Payment?> GetByIdAsync(Guid paymentId);
        Task<Payment> CreateAsync(Payment payment);
    }
}
