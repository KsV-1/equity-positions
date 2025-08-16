using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityPositions.Models;

public record Position
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string positionId { get; set; }
    public string symbol { get; set; } 
    public int quantity { get; set; }   
}