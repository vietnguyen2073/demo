namespace ReportService.DTOs.StatisticDTOs
{
    public class ReportFilterDto
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string GroupBy { get; set; } = "day"; // "day" hoặc "month"
        public int Limit { get; set; } = 5;
    }
}
