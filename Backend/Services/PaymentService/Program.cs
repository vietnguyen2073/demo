using Microsoft.EntityFrameworkCore;
using PaymentService.BackgroundService;
using PaymentService.Data;
using PaymentService.Events.Interface;
using PaymentService.Events.RabbitMQ;
using PaymentService.Repository;
using PaymentService.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()  // Cho phép mọi nguồn (bao gồm localhost:4200)
              .AllowAnyMethod()  // Cho phép POST, GET, PUT...
              .AllowAnyHeader(); // Cho phép mọi Header
    });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPaymentService, PaymentService.Service.PaymentService>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddHostedService<RabbitMQListenService>();
builder.Services.AddScoped<IRabbitMQPublisher, RabbitMQPublisher>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
