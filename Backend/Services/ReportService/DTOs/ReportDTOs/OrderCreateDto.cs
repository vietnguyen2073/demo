using ReportService.Models;

namespace ReportService.DTOs
{
    public class OrderCreateDto
    {
        public Guid CustommerId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public List<OrderItemCreateDto> Items { get; set; } = [];
    }
}
