using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityPositions.Models;

public record Trade
{
    public string TradeId { get; set; }
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TransactionId { get; set; } // auto-generated
    public int Version { get; set; }
    public string Symbol { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
    public string Type { get; set; }// "Buy" or "Sell"
    public string Action { get; set; }
    public bool IsDelete { get; set; } = false;
}