using CollegeJournal.API.Data;
using CollegeJournal.API.Services;
using CollegeJournal.API.Hubs;
using Microsoft.EntityFrameworkCore;

// ← ДОБАВЬТЕ ЭТУ СТРОЧКУ ЕСЛИ НУЖНО ↓
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();  // ← ЭТОТ ВЫЗОВ ДОЛЖЕН БЫТЬ!

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<IStudentService, StudentService>();

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // ← ЭТИ ДВЕ СТРОЧКИ ТЕПЕРЬ ДОЛЖНЫ РАБОТАТЬ
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/notifications");

app.Run();