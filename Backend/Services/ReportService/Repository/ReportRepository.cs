using Microsoft.EntityFrameworkCore;
using ReportService.Data;
using ReportService.DTOs.StatisticDTOs;
using ReportService.Models;

namespace ReportService.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly ReportDbContext _context;

        public ReportRepository(ReportDbContext context) { 
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            try
            {
                var orderCreated = await _context.Order.AddAsync(order);
                await _context.SaveChangesAsync();
                return orderCreated.Entity;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in CreateAsync (Repository): " + e);
                throw;
            }
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            try
            {
                var paymentCreated = await _context.Payment.AddAsync(payment);
                await _context.SaveChangesAsync();

                return paymentCreated.Entity;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Payment created: {ex}");
                throw;
            }
        }

        // 1. Thống kê doanh thu/đơn hàng theo ngày hoặc tháng
        public async Task<List<RevenueStatsDto>> GetRevenueStatsAsync(ReportFilterDto filter)
        {
            var query = _context.Order.AsQueryable(); // Hoặc _context.Orders tùy tên bạn đặt

            // 1. Lọc dữ liệu
            if (filter.From.HasValue)
                query = query.Where(o => o.CreatedAt >= filter.From.Value);
            if (filter.To.HasValue)
                query = query.Where(o => o.CreatedAt <= filter.To.Value);

            // 2. Group và lấy dữ liệu thô (Chưa format String vội)
            if (filter.GroupBy?.ToLower() == "month")
            {
                // Group theo tháng
                var rawData = await query
                    .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Count = g.Count(),
                        Total = g.Sum(x => x.TotalAmount)
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToListAsync(); // <--- Thực thi SQL tại đây

                // 3. Format dữ liệu trên RAM (C#) -> An toàn tuyệt đối
                return rawData.Select(x => new RevenueStatsDto
                {
                    DateLabel = $"{x.Month}/{x.Year}",
                    TotalOrders = x.Count,
                    TotalRevenue = x.Total
                }).ToList();
            }
            else // Mặc định theo Ngày
            {
                // Group theo ngày
                var rawData = await query
                    .GroupBy(x => x.CreatedAt.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.Count(),
                        Total = g.Sum(x => x.TotalAmount)
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync(); // <--- Thực thi SQL tại đây

                // 3. Format dữ liệu trên RAM
                return rawData.Select(x => new RevenueStatsDto
                {
                    DateLabel = x.Date.ToString("yyyy-MM-dd"),
                    TotalOrders = x.Count,
                    TotalRevenue = x.Total
                }).ToList();
            }
        }

        // 2. Mặt hàng bán chạy nhất (Theo Quantity)
        public async Task<List<TopProductDto>> GetTopSellingProductsAsync(ReportFilterDto filter)
        {
            // Join Order -> OrderItems để lọc theo ngày của Order
            var query = from item in _context.OrderItem
                        join order in _context.Order on item.OrderId equals order.Id
                        where (!filter.From.HasValue || order.CreatedAt >= filter.From)
                           && (!filter.To.HasValue || order.CreatedAt <= filter.To)
                        group item by item.ProductName into g
                        select new TopProductDto
                        {
                            ProductName = g.Key,
                            TotalQuantitySold = g.Sum(x => x.Quantity),
                            // Tính tổng tiền luôn để hiển thị nếu cần
                            TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                        };

            // Sắp xếp giảm dần theo Số Lượng
            return await query
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(filter.Limit)
                .ToListAsync();
        }

        // 3. Mặt hàng doanh thu cao nhất (Theo TotalPrice)
        public async Task<List<TopProductDto>> GetTopRevenueProductsAsync(ReportFilterDto filter)
        {
            var query = from item in _context.OrderItem
                        join order in _context.Order on item.OrderId equals order.Id
                        where (!filter.From.HasValue || order.CreatedAt >= filter.From
                           && (!filter.To.HasValue || order.CreatedAt <= filter.To))
                        group item by item.ProductName into g
                        select new TopProductDto
                        {
                            ProductName = g.Key,
                            TotalQuantitySold = g.Sum(x => x.Quantity),
                            // Tính tổng tiền: Quantity * UnitPrice
                            TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                        };

            // Sắp xếp giảm dần theo Doanh Thu
            return await query
                .OrderByDescending(x => x.TotalRevenue)
                .Take(filter.Limit)
                .ToListAsync();
        }
    }
}
