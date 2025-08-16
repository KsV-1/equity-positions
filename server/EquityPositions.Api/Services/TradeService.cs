using EquityPositions.Models;
using EquityPositions.Repositories;

namespace EquityPositions.Services
{
    public class TradeService
    {
        private readonly ITradeRepository _tradeRepo;
        private readonly IPositionRepository _positionRepo;

        public TradeService(ITradeRepository tradeRepo, IPositionRepository positionRepo)
        {
            _tradeRepo = tradeRepo;
            _positionRepo = positionRepo;
        }

        // Get all trades
        public IEnumerable<Trade> GetTrades() => _tradeRepo.GetAll();

        // Get single trade by TransactionId (PK)
        public Trade? GetTradeById(string transactionId) => _tradeRepo.GetTradeById(transactionId);

        // Add a new trade
        public Trade AddTrade(Trade trade)
        {
            _tradeRepo.AddTrade(trade);
            return trade;
        }

        // Update existing trade (history-preserving)
        public Trade? UpdateTrade(string transactionId, Trade updatedTrade)
        {
            var existingTrade = _tradeRepo.GetTradeById(transactionId);
            if (existingTrade == null) return null;

            // Delegate update to repository (history + versioning handled there)
            _tradeRepo.UpdateTrade(updatedTrade);

            return updatedTrade;
        }

        // Delete trade (history-preserving)
        public bool DeleteTrade(string transactionId)
        {
            var trade = _tradeRepo.GetTradeById(transactionId);
            if (trade == null) return false;

            _tradeRepo.DeleteTrade(transactionId);
            return true;
        }
    }
}
