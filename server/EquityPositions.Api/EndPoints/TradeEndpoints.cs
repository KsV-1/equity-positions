using EquityPositions.Models;
using EquityPositions.Services;

namespace EquityPositions.Endpoints;

public static class TradeEndpoints
{
    public static void MapTradeEndpoints(this WebApplication app)
    {
        // Get all trades
        app.MapGet("/api/trades", (TradeService service) => service.GetTrades());

        // Get single trade by ID
        app.MapGet("/api/trades/{id:int}", (string id, TradeService service) =>
        {
            var trade = service.GetTradeById(id);
            return trade is not null ? Results.Ok(trade) : Results.NotFound();
        });

        // Create new trade
        app.MapPost("/api/trades", (Trade trade, TradeService service) =>
        {
            var createdTrade = service.AddTrade(trade);
            return Results.Created($"/api/trades/{createdTrade.TradeId}", createdTrade);
        });

        // Update existing trade
        app.MapPut("/api/trades/{id:int}", (string id, Trade updatedTrade, TradeService service) =>
        {
            var trade = service.UpdateTrade(id, updatedTrade);
            return trade is not null ? Results.Ok(trade) : Results.NotFound();
        });

        // Delete trade
        app.MapDelete("/api/trades/{id:int}", (string id, TradeService service) =>
        {
            var success = service.DeleteTrade(id);
            return success ? Results.Ok() : Results.NotFound();
        });
    }
}
