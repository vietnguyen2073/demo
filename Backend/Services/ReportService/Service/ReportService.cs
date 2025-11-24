using ReportService.DTOs;
using ReportService.DTOs.StatisticDTOs;
using ReportService.Models;
using ReportService.Repository;

namespace ReportService.Service
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repo;

        public ReportService(IReportRepository repo)
        {
            _repo = repo;
        }

        public async Task<PaymentDto> CreatePaymentAsync(PaymentCreateDto paymentDto)
        {
            try
            {
                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = paymentDto.OrderId,
                    TotalAmount = paymentDto.TotalAmount,
                    CreatedAt = DateTime.UtcNow,
                    Status = PaymentStatus.Success
                };

                await _repo.CreatePaymentAsync(payment);

                var paymentCreated = new PaymentDto
                {
                    Id = payment.Id,
                    OrderId = payment.OrderId,
                    TotalAmount = paymentDto.TotalAmount,
                    CreateAt = payment.CreatedAt,
                    Status = PaymentStatus.Success
                };

                return paymentCreated;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;
            }
        }

        public async Task<OrderDto> CreateOrderAsync(OrderCreateDto orderDto)
        {
            try
            {
                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    CustommerId = orderDto.CustommerId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = PaymentStatus.Pending,
                    Items = [.. orderDto.Items.Select(i => new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = i.ProductName,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity,
                        Description = i.Description,
                        ImageUrl= i.ImageUrl,
                    })]
                };

                order.TotalAmount = order.Items.Sum(i => i.TotalPrice);
                order.Items.Select(i => i.OrderId = order.Id);

                await _repo.CreateOrderAsync (order);

                var orderCreatedDto = new OrderDto
                {
                    Id = order.Id,
                    CustommerId = order.CustommerId,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Items = [.. order.Items.Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        OrderId = i.OrderId,
                        ProductName = i.ProductName,
                        Description = i.Description,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity,
                        TotalPrice = i.TotalPrice,
                        ImageUrl = i.ImageUrl,

                    })]  //Có thể dùng ToList() để thay thế [.. ]
                };

                return orderCreatedDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in CreateAsync (Service): " + ex);
                throw;
            }
        }

        public async Task<List<RevenueStatsDto>> GetRevenueStatsAsync(ReportFilterDto filter)
        {
            return await _repo.GetRevenueStatsAsync(filter);
        }

        public async Task<List<TopProductDto>> GetTopSellingProductsAsync(ReportFilterDto filter)
        {
            return await _repo.GetTopSellingProductsAsync(filter);
        }

        public async Task<List<TopProductDto>> GetTopRevenueProductsAsync(ReportFilterDto filter)
        {
            return await _repo.GetTopRevenueProductsAsync(filter);
        }
    }
}
