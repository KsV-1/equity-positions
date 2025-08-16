using EquityPositions.Models;
using EquityPositions.Repositories;

namespace EquityPositions.Services;

public class PositionService
{
    private readonly IPositionRepository _positionRepo;

    public PositionService(IPositionRepository positionRepo)
    {
        _positionRepo = positionRepo;
    }

    public IEnumerable<Position> GetPositions() => _positionRepo.GetAll();    
}
