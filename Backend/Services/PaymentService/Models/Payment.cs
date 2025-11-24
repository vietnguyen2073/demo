namespace PaymentService.Models
{
    public class Payment
    { 
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
