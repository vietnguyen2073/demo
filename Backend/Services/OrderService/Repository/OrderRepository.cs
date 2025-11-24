using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try { 
                var orders = await _context.Order
                .Include(o => o.Items)
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

                return orders;
            } catch (Exception e){ 
                Console.WriteLine("Error in GetAllAsync (Repository): " + e);
                throw;
            }
        }

        public async Task<Order?> GetByIdAsync(Guid orderId)
        {
            try
            {
                var order = await _context.Order.Include(o => o.Items).AsNoTracking().FirstOrDefaultAsync(o => o.Id == orderId);

                return order;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in GetByIdAsync (Repository): " + e);
                throw;
            }
        }
        public async Task<Order> CreateAsync(Order order)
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

        public async Task<Order> UpdateAsync(Order order)
        {
            try
            {
                var orderUpdate = _context.Order.Update(order);
                await _context.SaveChangesAsync();

                return orderUpdate.Entity;
            } catch (Exception e)
            {
                Console.WriteLine("Error in UpdateAsync (Repository): " + e);
                throw;
            }
        }

    }
}
