using ReportService.DTOs.StatisticDTOs;
using ReportService.Models;

namespace ReportService.Repository
{
    public interface IReportRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Payment> CreatePaymentAsync(Payment payment);

        // Các hàm thống kê (Query) trả về DTO kết quả
        //Task<List<RevenueDto>> GetRevenueAsync(ReportFilterDto filterDto);
        //Task<List<TopProductsDto>> GetTopProductsAsync(ReportFilterDto filter);
        //Task<OverviewDto> GetOverviewAsync(DateTime date);

        Task<List<RevenueStatsDto>> GetRevenueStatsAsync(ReportFilterDto filter);

        // 2. Mặt hàng bán chạy nhất (theo số lượng)
        Task<List<TopProductDto>> GetTopSellingProductsAsync(ReportFilterDto filter);

        // 3. Mặt hàng doanh thu cao nhất (theo tiền)
        Task<List<TopProductDto>> GetTopRevenueProductsAsync(ReportFilterDto filter);
    }
}
