namespace ReportService.DTOs.StatisticDTOs
{
    public class RevenueStatsDto
    {
        public string? DateLabel { get; set; } // Ví dụ: "2023-11-24" hoặc "2023-11"
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
