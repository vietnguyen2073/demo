using OrderService.Models;

namespace OrderService.DTOs
{
    public class OrderReadDto
    {
        public Guid Id { get; set; }
        public Guid CustommerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime UpdatedAt { get; set; }
        public PaymentStatus Status { get; set; }
        public List<OrderItemReadDto> Items { get; set; } = [];
    }
}
