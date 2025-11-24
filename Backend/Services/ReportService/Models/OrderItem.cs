namespace ReportService.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public decimal GetTotalAmount()
        {
            return UnitPrice * Quantity;
        }
    }
}
