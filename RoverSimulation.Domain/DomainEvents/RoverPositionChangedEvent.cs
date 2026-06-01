using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.DomainEvents;

public sealed record RoverPositionChangedEvent(
    Guid Id,
    Guid SimulationId,
    string RoverId,
    int X,
    int Y,
    DateTimeOffset OccurredAt) : IDomainEvent
{
    public const string EventType = "simulation.rover_position_changed";
    public string Type => EventType;

    public static RoverPositionChangedEvent For(SimulationId simulationId, RoverId roverId, int x, int y) =>
        new(Guid.NewGuid(), simulationId.Value, roverId.Value, x, y, DateTimeOffset.UtcNow);
}
