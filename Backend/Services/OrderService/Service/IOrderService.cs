using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Service
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderReadDto>> GetAllAsync();
        Task<OrderReadDto> GetByIdAsync(Guid orderId);
        Task<OrderReadDto> CreateAsync(OrderCreateDto orderDto);
        Task<OrderReadDto> UpdateAsync(OrderUpdateDto orderDto);
    }
}
