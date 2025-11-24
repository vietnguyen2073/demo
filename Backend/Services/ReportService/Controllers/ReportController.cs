using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReportService.DTOs.StatisticDTOs;
using ReportService.Service;

namespace ReportService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _service;

        public ReportController(IReportService service)
        {
            _service = service;
        }

        // 1. API Thống kê doanh thu
        // GET: api/report/revenue?fromDate=2023-01-01&groupBy=month
        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenueStats([FromQuery] ReportFilterDto filter)
        {
            var result = await _service.GetRevenueStatsAsync(filter);
            return Ok(result);
        }

        // 2. API Top sản phẩm bán chạy (theo số lượng)
        // GET: api/report/top-selling?limit=5
        [HttpGet("top-selling")]
        public async Task<IActionResult> GetTopSelling([FromQuery] ReportFilterDto filter)
        {
            var result = await _service.GetTopSellingProductsAsync(filter);
            return Ok(result);
        }

        // 3. API Top sản phẩm doanh thu cao (theo tiền)
        // GET: api/report/top-revenue?limit=5
        [HttpGet("top-revenue")]
        public async Task<IActionResult> GetTopRevenue([FromQuery] ReportFilterDto filter)
        {
            var result = await _service.GetTopRevenueProductsAsync(filter);
            return Ok(result);
        }
    }
}
