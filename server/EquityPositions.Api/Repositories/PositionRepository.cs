using EquityPositions.Data;
using EquityPositions.Models;

namespace EquityPositions.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Position> GetAll()
    {
        return _context.Positions.ToList();    }    
    
}
