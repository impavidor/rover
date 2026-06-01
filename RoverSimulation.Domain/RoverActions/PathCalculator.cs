using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal class PathCalculator : IPathCalculator
{
    public Result<ITile, Failure> CalculateNextTile(ISimulationEngine simulation, ITile current, Direction direction)
    {
        var nextPositionResult = current.Position.CreateNext(direction);
        if (nextPositionResult.IsFailure)
            return new MovementOutOfBoundsFailure(current.Position);

        var nextTileRes = simulation.GetTileAt(nextPositionResult.Value);
        if (nextTileRes.HasNoValue)
            return new MovementOutOfBoundsFailure(current.Position);

        return Result.Success<ITile, Failure>(nextTileRes.Value);
    }
}
