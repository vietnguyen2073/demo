using ReportService.DTOs;
using ReportService.DTOs.StatisticDTOs;
using ReportService.Models;

namespace ReportService.Service
{
    public interface IReportService
    {
        Task<OrderDto> CreateOrderAsync(OrderCreateDto orderDto);
        Task<PaymentDto> CreatePaymentAsync(PaymentCreateDto paymentDto);

        // Các hàm thống kê
        //Task<List<RevenueDto>> GetRevenueAsync(ReportFilterDto filterDto);
        //Task<List<TopProductsDto>> GetTopProductsAsync(ReportFilterDto filter);
        //Task<OverviewDto> GetOverviewAsync(DateTime date);

        // 1. Thống kê doanh thu theo ngày/tháng
        Task<List<RevenueStatsDto>> GetRevenueStatsAsync(ReportFilterDto filter);

        // 2. Mặt hàng bán chạy nhất (theo số lượng)
        Task<List<TopProductDto>> GetTopSellingProductsAsync(ReportFilterDto filter);

        // 3. Mặt hàng doanh thu cao nhất (theo tiền)
        Task<List<TopProductDto>> GetTopRevenueProductsAsync(ReportFilterDto filter);
    }
}
