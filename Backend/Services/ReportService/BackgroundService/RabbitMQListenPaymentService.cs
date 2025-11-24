using Newtonsoft.Json;
using ReportService.DTOs;
using ReportService.Events.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using ReportService.Service;
//using Microsoft.Extensions.Hosting;

namespace ReportService.BackgroundService
{
    // Nhớ kế thừa BackgroundService
    public class RabbitMQListenPaymentService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly IServiceProvider _serviceProvider;

        // Cấu hình cứng cho khớp với OrderService
        private readonly string _queueName = "report_queue"; // Tên hàng đợi riêng của Payment
        private readonly string _exchangeName = "report_exchange";   // Phải trùng với Publisher bên Order
        private readonly string _routingKey = "payment.completed";      // Phải trùng với Publisher bên Order

        // 1. Constructor phải là PUBLIC
        public RabbitMQListenPaymentService(IServiceProvider serviceProvider)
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

                    var reportEvent = JsonConvert.DeserializeObject<PaymentCreateDto>(message);

                    if (reportEvent != null)
                    {
                        // Vì BackgroundService là Singleton, còn IPaymentService là Scoped
                        // Nên phải tạo scope thủ công để gọi Service
                        using var scope = _serviceProvider.CreateScope();
                        var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();

                        // --- LƯU Ý: Đảm bảo PaymentCreateDto của bạn có các trường này ---

                        await reportService.CreatePaymentAsync(reportEvent);

                       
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