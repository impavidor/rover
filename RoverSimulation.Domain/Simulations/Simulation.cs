using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.DomainEvents;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Simulations;

internal class Simulation : AggregateRoot<SimulationId>, ISimulation, ISimulationEngine
{
    private Map? _map;
    private readonly Dictionary<RoverId, Rover> _deployedRovers = [];
    private readonly Dictionary<RoverId, TileId> _occupancy = [];
    private readonly SimulationSettings _settings;
    private readonly IEnumerable<IRoverActionHandler> _actionHandlers;

    internal Simulation(SimulationId id, SimulationSettings settings, IEnumerable<IRoverActionHandler> actionHandlers) : base(id)
    {
        _settings = settings;
        _actionHandlers = actionHandlers;
    }

    public bool IsMapSet => _map is not null;

    public bool IsDeployd(RoverId roverId)
    {
        return _deployedRovers.ContainsKey(roverId);
    }

    public Maybe<ITile> GetTileAt(Position value)
    {
        if (!IsMapSet)
            return Maybe<ITile>.None;

        return _map!.GetTileAt(value).Map(t => (ITile)t);
    }

    public Maybe<Direction> GetRoverOrientation(RoverId roverId)
    {
        return _deployedRovers.TryGetValue(roverId, out var rover)
            ? rover.Orientation
            : Maybe<Direction>.None;
    }

    public Maybe<Position> GetRoverPosition(RoverId roverId)
    {
        if (!IsMapSet)
            return Maybe<Position>.None;

        var tileId = _occupancy.ContainsKey(roverId) ? _occupancy[roverId] : null;
        if (tileId is null)
            return Maybe<Position>.None;

        return _map!.GetTileById(tileId).Value.Position;
    }

    public Maybe<ITile> GetTileOccupiedBy(RoverId id)
    {
        if (!IsMapSet)
            return Maybe<ITile>.None;

        return _occupancy.TryGetValue(id, out var tileId)
             ? _map!.GetTileById(tileId).Map(x => (ITile)x)
             : Maybe<ITile>.None;
    }

    public Maybe<IRover> GetRover(RoverId roverId)
    {
        return _deployedRovers.TryGetValue(roverId, out var rover)
             ? rover
             : Maybe<IRover>.None;
    }

    public Result<Empty, Failure> CreateMap(Map map)
    {
        if (IsMapSet)
            return Result.Failure<Empty, Failure>(new MapAlreadyPresentFailure());

        _map = map;
        RaiseDomainEvent(SimulationMapCreatedEvent.For(Id, map.TileCount));
        return Result.Success<Empty, Failure>(Empty.Value);
    }

    public Result<Empty, Failure> DeployBasicRover(RoverId roverId, Direction orientation, Position position)
    {
        if (!IsMapSet)
            return Result.Failure<Empty, Failure>(new MapNotSetFailure());

        if (_deployedRovers.Count >= _settings.MaxDeployedRovers)
            return Result.Failure<Empty, Failure>(new MaxDeployedRoversReachedFailure(_settings.MaxDeployedRovers));

        var tileResult = _map!.GetTileAt(position);
        if (tileResult.HasNoValue)
            return Result.Failure<Empty, Failure>(new DeployFailedFailure("position is outside the map boundaries."));

        var tile = tileResult.Value;
        var rover = new BasicRover(roverId, orientation);

        var addResult = tile.AddRover(rover.Id);
        if (addResult.IsFailure)
            return Result.Failure<Empty, Failure>(addResult.Error);

        _deployedRovers[rover.Id] = rover;
        _occupancy[rover.Id] = tile.Id;

        RaiseDomainEvent(RoverDeployedEvent.For(Id, rover.Id, position));

        return Result.Success<Empty, Failure>(Empty.Value);
    }

    public Result<Empty, Failure> ApplyRoverAction(IRoverAction action)
    {
        var handler = _actionHandlers.SingleOrDefault(h => h.Accepts(action))
            ?? throw new InvalidOperationException($"No action handler accepts action '{action.GetType().Name}'.");

        var result = handler.Handle(action, this);
        if (result.IsFailure)
            return Result.Failure<Empty, Failure>(result.Error);

        return Result.Success<Empty, Failure>(Empty.Value);
    }

    public Result<Empty, Failure> ChangeRoverTile(RoverId roverId, TileId from, TileId to)
    {
        if (!IsMapSet)
            return Result.Failure<Empty, Failure>(new MapNotSetFailure());

        if (!_deployedRovers.ContainsKey(roverId))
            return Result.Failure<Empty, Failure>(new RoverNotDeployedFailure(roverId));

        var fromTileRes = _map!.GetTileById(from);
        if (fromTileRes.HasNoValue)
            return Result.Failure<Empty, Failure>(new TileNotExitsFailure(from));

        var toTileRes = _map!.GetTileById(to);
        if (toTileRes.HasNoValue)
            return Result.Failure<Empty, Failure>(new TileNotExitsFailure(to));

        var fromTile = fromTileRes.Value;
        var toTile = toTileRes.Value;


        if (!fromTile.Spots.Contains(roverId))
            return Result.Failure<Empty, Failure>(new RoverNotOnTileFailure(roverId, fromTile.Position));

        var addResult = toTile.AddRover(roverId);
        if (addResult.IsFailure)
            return addResult;

        fromTile.RemoveRover(roverId);
        _occupancy[roverId] = toTile.Id;

        RaiseDomainEvent(RoverPositionChangedEvent.For(Id, roverId, toTile.Position.X, fromTile.Position.Y));

        return Result.Success<Empty, Failure>(Empty.Value);
    }

    public Result<Empty, Failure> ChangeRoverOrientation(RoverId id, Direction newOrientation)
    {
        if (!_deployedRovers.ContainsKey(id))
            return Result.Failure<Empty, Failure>(new RoverNotDeployedFailure(id));

        var rover = _deployedRovers[id];

        rover.ChangeOrientation(newOrientation);

        RaiseDomainEvent(RoverOrientationChangedEvent.For(Id, id, rover.Orientation));

        return Result.Success<Empty, Failure>(Empty.Value);
    }
}
