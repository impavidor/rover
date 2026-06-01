using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.DomainEvents;

public sealed record RoverDeployedEvent(
    Guid Id,
    Guid SimulationId,
    string RoverId,
    int X,
    int Y,
    DateTimeOffset OccurredAt) : IDomainEvent
{
    public const string EventType = "simulation.rover_deployed";
    public string Type => EventType;

    public static RoverDeployedEvent For(SimulationId simulationId, RoverId roverId, Position position) =>
        new(Guid.NewGuid(), simulationId.Value, roverId.Value, position.X, position.Y, DateTimeOffset.UtcNow);
}
