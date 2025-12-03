using MonitoringStationAPI.Database;
using Microsoft.Extensions.Configuration;
using MonitoringStationAPI.Data;
using MonitoringStationAPI.Service;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=WeatherAPI.db";
// builder.Services.AddSqlite<SensorDb>(connectionString);
builder.Services.AddEndpointsApiExplorer();
 // Register MongoDB settings from configuration
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDB"));

// Register MongoDB context and services
builder.Services.AddScoped<MongoConfig>();
builder.Services.AddScoped<WarningMessageClass>();
builder.Services.AddScoped<MongoConfig>();
builder.Services.AddScoped<DatabaseService>();

builder.Services.AddSwaggerGen();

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
