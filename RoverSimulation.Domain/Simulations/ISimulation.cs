using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Simulations;

public interface ISimulation
{
    bool IsMapSet { get; }
    bool IsDeployd(RoverId roverId);
    Result<Empty, Failure> CreateMap(Map map);
    Result<Empty, Failure> DeployBasicRover(RoverId roverId, Direction orientation, Position position);
    Result<Empty, Failure> ApplyRoverAction(IRoverAction action);
    Maybe<ITile> GetTileAt(Position position);
    Maybe<Direction> GetRoverOrientation(RoverId roverId);
    Maybe<Position> GetRoverPosition(RoverId roverId);
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
