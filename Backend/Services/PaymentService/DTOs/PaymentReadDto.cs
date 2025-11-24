using PaymentService.Models;

namespace PaymentService.DTOs
{
    public class PaymentReadDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreateAt { get; set; }
        public PaymentStatus Status { get; set; }
    }
}
