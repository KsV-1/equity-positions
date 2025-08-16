using EquityPositions.Models;

namespace EquityPositions.Repositories;

public interface IPositionRepository
{
    IEnumerable<Position> GetAll();
}
