namespace ReportService.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustommerId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime UpdatedAt { get; set; }
        public PaymentStatus Status { get; set; }
        public List<OrderItem> Items { get; set; } = [];
    }
}
