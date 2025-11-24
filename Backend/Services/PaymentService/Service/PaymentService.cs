using PaymentService.DTOs;
using PaymentService.Events.Interface;
using PaymentService.Events.Models;
using PaymentService.Models;
using PaymentService.Repository;

namespace PaymentService.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly IRabbitMQPublisher _rabbitMq;

        public PaymentService(IPaymentRepository repo, IRabbitMQPublisher rabbitMq)
        {
            _repo = repo;
            _rabbitMq = rabbitMq;
        }

        public async Task<IEnumerable<PaymentReadDto>> GetAllAsync()
        {
            try
            {
                var payment = await _repo.GetAllAsync();

                var paymentDto = payment.Select(p => new PaymentReadDto
                {
                    Id = p.Id,
                    OrderId = p.OrderId,
                    TotalAmount = p.TotalAmount,
                    CreateAt = p.CreatedAt,
                    Status = p.Status
                });

                return paymentDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }

        public async Task<PaymentReadDto> CreateAsync(PaymentCreateDto paymentDto) 
        {
            try
            {
                var payment = new Payment 
                { 
                    Id = Guid.NewGuid(),
                    OrderId = paymentDto.OrderId,
                    TotalAmount = paymentDto.TotalAmount,
                    CreatedAt = DateTime.UtcNow,
                    Status = PaymentStatus.Success
                };

                await _repo.CreateAsync(payment);

                var paymentMessage = new PaymentCompletedEvent
                {
                    OrderId = payment.OrderId,
                    Status = payment.Status,
                };

                _rabbitMq.Publish(paymentMessage, "payment_exchange", "payment.complete"); //Gửi cho Order

                _rabbitMq.Publish(paymentDto, "report_exchange", "payment.completed"); //Gửi cho Report

                var paymentCreated = new PaymentReadDto
                {
                    Id = payment.Id,
                    OrderId = payment.OrderId,
                    TotalAmount = paymentDto.TotalAmount,
                    CreateAt = payment.CreatedAt,
                    Status = PaymentStatus.Success
                };

                return paymentCreated;
            }
            catch (Exception ex) { 
                Console.WriteLine($"{ex.Message}");
                throw;
            }
        }
    }
}
