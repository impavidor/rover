using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal class PathValidator : IPathValidator
{
    public Result<Empty, Failure> CanNavigateTile(IRover rover, ITile nextTile)
    {
        if (!rover.CanNavigate(nextTile.Terrain))
            return new TerrainNotHandledFailure(nextTile.Terrain);

        if (!nextTile.CanAddRover(rover.Id))
            return new TileFullFailure(nextTile.Position);

        return Result.Success<Empty, Failure>(new Empty());
    }
}
