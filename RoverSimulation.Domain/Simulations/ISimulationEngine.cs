using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Simulations;

internal interface ISimulationEngine
{
    bool IsMapSet { get; }
    bool IsDeployd(RoverId roverId);
    Maybe<ITile> GetTileAt(Position position);
    Maybe<Direction> GetRoverOrientation(RoverId roverId);
    Maybe<Position> GetRoverPosition(RoverId roverId);
    Maybe<ITile> GetTileOccupiedBy(RoverId roverId);
    Maybe<IRover> GetRover(RoverId roverId);
    Result<Empty, Failure> ChangeRoverTile(RoverId roverId, TileId from, TileId to);
    Result<Empty, Failure> ChangeRoverOrientation(RoverId roverId, Direction newOrientation);
}
