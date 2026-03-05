using AIEmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// DB-First SQL Server connection ✔
builder.Services.AddDbContext<AiemployeeInsightsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TestAPIConnection"))
);

// Swagger ✔
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
