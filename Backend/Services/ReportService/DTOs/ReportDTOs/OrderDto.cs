using ReportService.Models;

namespace ReportService.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid CustommerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime UpdatedAt { get; set; }
        public PaymentStatus Status { get; set; }
        public List<OrderItemDto> Items { get; set; } = [];
    }
}
