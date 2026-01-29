using FlowAccountWorkshop.Data;
using FlowAccountWorkshop.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

string? masterConnectionString = builder.Configuration.GetConnectionString("PostgresMaster");
if (string.IsNullOrEmpty(masterConnectionString))
{
    throw new InvalidOperationException("The connection string is not configured.");
}
builder.Services.AddDbContext<MasterContext>(option =>
{
    option.UseNpgsql(masterConnectionString, contextOptionsBuilder => contextOptionsBuilder.EnableRetryOnFailure());
});
builder.Services.AddScoped<MainContext>();
builder.Services.AddScoped<IBaseRepository, BaseRepository>();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
