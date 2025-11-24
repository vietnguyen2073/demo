using OrderService.DTOs;
using OrderService.Events.Interface;
using OrderService.Events.Models;
using OrderService.Models;
using OrderService.Repository;

namespace OrderService.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IRabbitMQPublisher _rabbitMq;

        public OrderService(IOrderRepository repo, IRabbitMQPublisher rabbitMq)
        {
            _repo = repo;
            _rabbitMq = rabbitMq;

        }

        public async Task<IEnumerable<OrderReadDto>> GetAllAsync()
        {
            try
            {
                var orders = await _repo.GetAllAsync();

                var ordersDto = orders.Select(o => new OrderReadDto
                {
                    Id = o.Id,
                    CustommerId = o.CustommerId,
                    CreatedAt = o.CreatedAt,
                    UpdatedAt = o.UpdatedAt,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Items = [..o.Items.Select(i => new OrderItemReadDto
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
                });

                return ordersDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllAsync (Service): " + ex);
                throw;
            }
        }

        public async Task<OrderReadDto> GetByIdAsync(Guid orderId)
        {
            var order = await _repo.GetByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException($"NotFound order (orderId: {orderId})");
            }
            ;

            var orderDto = new OrderReadDto
            {
                Id = order.Id,
                CustommerId = order.CustommerId,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Items = [.. order.Items.Select(i => new OrderItemReadDto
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

            return orderDto;
        }

        public async Task<OrderReadDto> CreateAsync(OrderCreateDto orderDto)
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

                await _repo.CreateAsync(order);


                var orderMessage = new OrderCreatedEvent
                {
                    OrderId = order.Id,
                    TotalAmount = order.TotalAmount
                };

                _rabbitMq.Publish(orderMessage, "order_exchange", "order.created"); // Gửi cho Payment

                _rabbitMq.Publish(orderDto, "report_exchange", "order.created"); // Gửi cho Report 

                var orderCreatedDto = new OrderReadDto
                {
                    Id = order.Id,
                    CustommerId = order.CustommerId,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Items = [.. order.Items.Select(i => new OrderItemReadDto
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


        public async Task<OrderReadDto> UpdateAsync(OrderUpdateDto orderDto)
        {
            try
            {
                var order = await _repo.GetByIdAsync(orderDto.OrderId);
                if (order == null)
                {
                    throw new KeyNotFoundException($"NotFound order (orderId: {orderDto.OrderId})");
                }

                order.Status = orderDto.Status;

                await _repo.UpdateAsync(order);

                var orderCreatedDto = new OrderReadDto
                {
                    Id = order.Id,
                    CustommerId = order.CustommerId,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Items = [.. order.Items.Select(i => new OrderItemReadDto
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
            } catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateAsync (Service): " + ex);
                throw;
            }
        }
    }
}