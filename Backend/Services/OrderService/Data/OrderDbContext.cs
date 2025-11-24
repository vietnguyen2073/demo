using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }
        public DbSet<Order> Order { get; set; } = null!;
        public DbSet<OrderItem> OrderItem { get; set; } = null!;

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // Cấu hình mối quan hệ 1-n (Order - OrderItems)
        //    // Nếu đặt tên chuẩn theo convention thì EF tự hiểu, nhưng khai báo rõ vẫn tốt hơn
        //    modelBuilder.Entity<Order>()
        //        .HasMany(o => o.Items)
        //        .WithOne()
        //        .HasForeignKey(i => i.OrderId);

        //    base.OnModelCreating(modelBuilder);
        //}
    }
}
