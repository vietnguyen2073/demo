using Newtonsoft.Json;
using PaymentService.DTOs;
using PaymentService.Events.Models; // Đảm bảo bạn đã tạo class OrderCreatedEvent
using PaymentService.Service;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
//using Microsoft.Extensions.Hosting;

namespace PaymentService.BackgroundService
{
    // Nhớ kế thừa BackgroundService
    public class RabbitMQListenService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly IServiceProvider _serviceProvider;

        // Cấu hình cứng cho khớp với OrderService
        private readonly string _queueName = "order_create"; // Tên hàng đợi riêng của Payment
        private readonly string _exchangeName = "order_exchange";   // Phải trùng với Publisher bên Order
        private readonly string _routingKey = "order.created";      // Phải trùng với Publisher bên Order

        // 1. Constructor phải là PUBLIC
        public RabbitMQListenService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672
            };

            // Tạo kết nối
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Khai báo Exchange (để đảm bảo nó tồn tại)
            _channel.ExchangeDeclare(_exchangeName, ExchangeType.Direct, durable: true);

            // Khai báo Queue
            _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);

            // Gắn Queue vào Exchange
            _channel.QueueBind(_queueName, _exchangeName, _routingKey);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    Console.WriteLine($"--> PaymentService nhận được Message: {message}");

                    var orderEvent = JsonConvert.DeserializeObject<OrderCreatedEvent>(message);

                    if (orderEvent != null)
                    {
                        // Vì BackgroundService là Singleton, còn IPaymentService là Scoped
                        // Nên phải tạo scope thủ công để gọi Service
                        using var scope = _serviceProvider.CreateScope();
                        var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

                        // --- LƯU Ý: Đảm bảo PaymentCreateDto của bạn có các trường này ---
                        var paymentDto = new PaymentCreateDto
                        {
                            OrderId = orderEvent.OrderId,
                            TotalAmount = orderEvent.TotalAmount
                        };

                        // Gọi hàm tạo thanh toán
                        await paymentService.CreateAsync(paymentDto);

                        Console.WriteLine("--> Đã tạo Payment thành công từ Event!");
                    }

                    // Xác nhận đã xử lý xong tin nhắn
                    _channel.BasicAck(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Lỗi khi xử lý Event: {ex.Message}");
                    // Có thể Nack (từ chối) để RabbitMQ gửi lại sau, hoặc Ack để bỏ qua lỗi
                    // _channel.BasicNack(ea.DeliveryTag, false, true); 
                }
            };

            _channel.BasicConsume(_queueName, autoAck: false, consumer: consumer);
            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            if (_channel.IsOpen) _channel.Close();
            if (_connection.IsOpen) _connection.Close();
            base.Dispose();
        }
    }
}