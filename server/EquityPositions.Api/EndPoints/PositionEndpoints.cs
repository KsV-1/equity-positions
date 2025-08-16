using EquityPositions.Models;
using EquityPositions.Services;

namespace EquityPositions.Endpoints;

public static class PositionEndpoints
{
    public static void MapPositionEndpoints(this WebApplication app)
    {
        app.MapGet("/api/positions", (PositionService service) => service.GetPositions());
    }
}
