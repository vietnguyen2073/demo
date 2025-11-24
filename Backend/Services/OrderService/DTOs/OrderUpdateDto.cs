using OrderService.Models;

namespace OrderService.DTOs
{
    public class OrderUpdateDto
    {
        public Guid OrderId { get; set; }
        public PaymentStatus Status { get; set; }
    }
}
