using EquityPositions.Repositories;
using EquityPositions.Services;
using EquityPositions.Endpoints;
using EquityPositions.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Use SQLite database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=trades.db"));
    //Repositories and services should be Scoped
builder.Services.AddScoped<ITradeRepository, TradeRepository>();
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<TradeService>();
builder.Services.AddScoped<PositionService>();
// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular dev URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
// Use CORS
app.UseCors("AllowAngularDev");
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();

// --- Root page ---
app.MapGet("/", () => Results.Content(
    "<html><head><title>Equity Positions</title></head>" +
    "<body style='font-family:Arial,sans-serif;text-align:center;margin-top:50px;'>" +
    "<h1>Equity Positions Server is Running!</h1>" +
    "<p>Use /api/trade and /api/position endpoints</p>" +
    "</body></html>", "text/html"));

// --- Map endpoints ---
app.MapTradeEndpoints();
app.MapPositionEndpoints();


using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
db.Database.EnsureCreated(); // creates a fresh DB based on the current model

app.Run();
