using EquityPositions.Data;
using EquityPositions.Models;
using Microsoft.EntityFrameworkCore;

namespace EquityPositions.Repositories
{
    public class TradeRepository : ITradeRepository
    {
        private readonly AppDbContext _context;

        public TradeRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all trades
        public IEnumerable<Trade> GetAll()
        {
            return _context.Trades.AsNoTracking().ToList();
        }

        // Get trade by ID
        public Trade? GetTradeById(string transactionId)
        {
            if (!int.TryParse(transactionId, out int TransactionId)) return null;
            return _context.Trades.FirstOrDefault(t => t.TransactionId == TransactionId);
        }

        // Add a new trade
        public void AddTrade(Trade trade)
        {
            using var transaction = _context.Database.BeginTransaction();

            _context.Trades.Add(trade);
            _context.SaveChanges(); // Save trade first to get TransactionId

            ApplyTradeToPosition(trade.Symbol, trade.Type, trade.Quantity, isReversal: false);

            _context.SaveChanges(); // Save position update
            transaction.Commit();
        }

        // Update an existing trade (preserve history with versioning)
        public void UpdateTrade(Trade trade)
        {
            var oldTrade = _context.Trades.FirstOrDefault(t => t.TransactionId == trade.TransactionId);
            if (oldTrade == null) return;

            using var transaction = _context.Database.BeginTransaction();

            // Reverse old trade from positions
            ApplyTradeToPosition(oldTrade.Symbol, oldTrade.Type, oldTrade.Quantity, isReversal: true);

            oldTrade.IsDelete = true;
            oldTrade.Action = "Cancel";
            _context.Trades.Update(oldTrade);

            // Create new trade with incremented version
            var newTrade = new Trade
            {
                Symbol = trade.Symbol,
                Type = trade.Type,
                Action = "Updated",
                Quantity = trade.Quantity,
                Version = oldTrade.Version + 1,   
                IsDelete = false,
                TradeId = oldTrade.TradeId        
            };

            _context.Trades.Add(newTrade);
            _context.SaveChanges();

            // Apply new trade to positions
            ApplyTradeToPosition(newTrade.Symbol, newTrade.Type, newTrade.Quantity, isReversal: false);

            _context.SaveChanges();
            transaction.Commit();
        }

        public void DeleteTrade(string id)
        {
            if (!int.TryParse(id, out int tradeId)) return;

            var oldTrade = _context.Trades.FirstOrDefault(t => t.TransactionId == tradeId);
            if (oldTrade == null) return;

            using var transaction = _context.Database.BeginTransaction();

            ApplyTradeToPosition(oldTrade.Symbol, oldTrade.Type, oldTrade.Quantity, isReversal: true);

            // Mark old trade as cancelled

            //oldTrade.Action = "Cancelled";
            oldTrade.IsDelete = true;
            _context.Trades.Update(oldTrade);

            // Add new cancelled trade with incremented version
            var cancelledTrade = new Trade
            {
                Symbol = oldTrade.Symbol,
                Type = oldTrade.Type,
                Action = "Cancel",
                Quantity = oldTrade.Quantity,
                Version = oldTrade.Version++, 
                IsDelete = true,
                TradeId = oldTrade.TradeId
            };
            _context.Trades.Add(cancelledTrade);

            _context.SaveChanges();
            transaction.Commit();
        }

        // Centralized position update (does NOT call SaveChanges)
        private void ApplyTradeToPosition(string symbol, string type, int quantity, bool isReversal)
        {
            int signedQty = type == "Buy" ? quantity : -quantity;
            if (isReversal) signedQty = -signedQty;

            var pos = _context.Positions.FirstOrDefault(p => p.symbol == symbol);

            if (pos != null)
            {
                pos.quantity += signedQty;
                _context.Positions.Update(pos);
            }
            else if (!isReversal)
            {
                _context.Positions.Add(new Position
                {
                    symbol = symbol,
                    quantity = signedQty
                });
            }
        }
    }
}
