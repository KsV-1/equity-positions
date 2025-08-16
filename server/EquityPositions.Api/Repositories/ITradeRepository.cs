using EquityPositions.Models;

namespace EquityPositions.Repositories;

public interface ITradeRepository
{
    // Get all trades
    IEnumerable<Trade> GetAll();

    // Get trade by ID
    Trade? GetTradeById(string id);

    // Add a new trade
    void AddTrade(Trade trade);

    // Update an existing trade
    void UpdateTrade(Trade trade);

    // Delete trade by ID
    void DeleteTrade(string id);
}
