using Microsoft.EntityFrameworkCore;
using ReportService.BackgroundService;
using ReportService.Data;
using ReportService.Repository;
using ReportService.Service;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()  // Cho phép mọi nguồn (bao gồm cái cổng 59578 lạ hoắc kia)
                   .AllowAnyMethod()  // Cho phép GET, POST, PUT...
                   .AllowAnyHeader(); // Cho phép mọi Header
        });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ReportDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IReportService, ReportService.Service.ReportService>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddHostedService<RabbitMQListenOrderService>();
builder.Services.AddHostedService<RabbitMQListenPaymentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
