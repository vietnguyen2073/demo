namespace PaymentService.DTOs
{
    public class PaymentCreateDto
    {
        public decimal TotalAmount { get; set; }
        public Guid OrderId { get; set; }
    }
}
