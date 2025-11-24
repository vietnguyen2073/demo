namespace ReportService.DTOs
{
    public class OrderItemCreateDto
    {
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public string? Description { get; set; }
        public int UnitPrice { get; set; }
        public string? ImageUrl { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public decimal GetTotalAmount()
        {
            return UnitPrice * Quantity;
        }
    }
}
