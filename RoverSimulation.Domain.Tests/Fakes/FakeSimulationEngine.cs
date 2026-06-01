using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.Tests.Fakes;

internal class FakeSimulationEngine : ISimulationEngine
{
    public bool IsMapSet { get; set; } = true;
    public bool IsDeploydResult { get; set; } = false;
    public List<ITile> Tiles { get; } = [];
    public Maybe<Direction> GetRoverOrientationResult { get; set; } = Maybe<Direction>.None;
    public Maybe<Position> GetRoverPositionResult { get; set; } = Maybe<Position>.None;
    public Maybe<ITile> GetTileOccupiedByResult { get; set; } = Maybe<ITile>.None;
    public Maybe<IRover> GetRoverResult { get; set; } = Maybe<IRover>.None;
    public Result<Empty, Failure> ChangeRoverTileResult { get; set; } = Result.Success<Empty, Failure>(Empty.Value);
    public Result<Empty, Failure> ChangeRoverOrientationResult { get; set; } = Result.Success<Empty, Failure>(Empty.Value);
    public List<(RoverId RoverId, TileId From, TileId To)> TileChanges { get; } = [];

    public bool IsDeployd(RoverId roverId) => IsDeploydResult;
    public Maybe<ITile> GetTileAt(Position position)
    {
        var tile = Tiles.FirstOrDefault(t => t.Position == position);
        return tile is not null ? Maybe<ITile>.From(tile) : Maybe<ITile>.None;
    }
    public Maybe<Direction> GetRoverOrientation(RoverId roverId) => GetRoverOrientationResult;
    public Maybe<Position> GetRoverPosition(RoverId roverId) => GetRoverPositionResult;
    public Maybe<ITile> GetTileOccupiedBy(RoverId roverId) => GetTileOccupiedByResult;
    public Maybe<IRover> GetRover(RoverId roverId) => GetRoverResult;
    public Result<Empty, Failure> ChangeRoverTile(RoverId roverId, TileId from, TileId to)
    {
        TileChanges.Add((roverId, from, to));
        return ChangeRoverTileResult;
    }
    public Result<Empty, Failure> ChangeRoverOrientation(RoverId roverId, Direction newOrientation) => ChangeRoverOrientationResult;
}
