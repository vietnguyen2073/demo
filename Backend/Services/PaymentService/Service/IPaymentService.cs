using PaymentService.DTOs;
using PaymentService.Models;

namespace PaymentService.Service
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentReadDto>> GetAllAsync();
        Task<PaymentReadDto> CreateAsync(PaymentCreateDto paymentDto);
    }
}
