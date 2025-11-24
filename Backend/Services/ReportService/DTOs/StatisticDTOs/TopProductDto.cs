namespace ReportService.DTOs.StatisticDTOs
{
    public class TopProductDto
    {
        public string? ProductName { get; set; }
        public int TotalQuantitySold { get; set; } // Số lượng bán ra
        public decimal TotalRevenue { get; set; }  // Doanh thu từ sản phẩm này
    }
}
