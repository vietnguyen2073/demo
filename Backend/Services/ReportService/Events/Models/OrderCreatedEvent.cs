namespace ReportService.Events.Models
{
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
