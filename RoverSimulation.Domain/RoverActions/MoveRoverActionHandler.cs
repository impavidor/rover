using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.DomainEvents;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal class MoveRoverActionHandler(IPathValidator pathValidator, IPathCalculator pathCalculator) : IRoverActionHandler
{
    public bool Accepts(IRoverAction action) => action is MoveRoverAction;

    public Result<Empty, Failure> Handle(IRoverAction action, ISimulationEngine simulation)
        => Handle((MoveRoverAction)action, simulation);

    private Result<Empty, Failure> Handle(MoveRoverAction action, ISimulationEngine simulation)
    {
        var roverResult = simulation.GetRover(action.RoverId);
        if (roverResult.HasNoValue)
            return Result.Failure<Empty, Failure>(new RoverNotDeployedFailure(action.RoverId));

        var rover = roverResult.Value;

        Capability capability = rover.RequiredCapabilityFor(action.Direction);
        if (!rover.CanDo(capability))
            return Result.Failure<Empty, Failure>(new RoverCantDoActionFailure(rover.Id, capability));

        var pathLenth = action.PathLength;

        var current = simulation.GetTileOccupiedBy(action.RoverId).Value;
        
        var validPathRes = GetValidPath(simulation, rover, current, action.Direction, pathLenth);
        if (validPathRes.IsFailure)
        {
            return Result.Failure<Empty, Failure>(validPathRes.Error);
        }

        return MoveAlongThePath(simulation,action.RoverId,validPathRes.Value,current);
    }


    private Result<Empty, Failure> MoveAlongThePath(ISimulationEngine simulation, RoverId roverId, IEnumerable<ITile> path,ITile current)
    {
        var from = current;
        foreach (var to in path)
        {
            var changeResult = simulation.ChangeRoverTile(
                roverId,
                from.Id,
                to.Id);

            if (changeResult.IsFailure)
                return Result.Failure<Empty, Failure>(changeResult.Error);

            from = to;
        }
 
        return Result.Success<Empty, Failure>(Empty.Value);
    }


    private Result<IEnumerable<ITile>, Failure> GetValidPath(
        ISimulationEngine simulation,
        IRover rover,
        ITile current,
        Direction direction,
        PathLength pathLength)
    {

        var currentTile = current;
        var path = new List<ITile>(pathLength.Value);
        for (var i = 0; i < pathLength.Value; i++)
        {
            var nextTileRes = pathCalculator.CalculateNextTile(simulation, currentTile, direction);
            if (nextTileRes.IsFailure)
            {
                return nextTileRes.Error;
            }

            var canNavigateResult = pathValidator.CanNavigateTile(rover, nextTileRes.Value);
            if (canNavigateResult.IsFailure)
            {
                return canNavigateResult.Error;
            }

            path.Add(nextTileRes.Value);
            currentTile = nextTileRes.Value;
        }

        return path;

    }

}
