using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.DomainEvents;

public sealed record RoverOrientationChangedEvent(
    Guid Id,
    Guid SimulationId,
    string RoverId,
    int Degrees,
    DateTimeOffset OccurredAt) : IDomainEvent
{
    public const string EventType = "simulation.rover_orientation_changed";
    public string Type => EventType;

    public static RoverOrientationChangedEvent For(SimulationId simulationId, RoverId roverId, Direction orientation) =>
        new(Guid.NewGuid(), simulationId.Value, roverId.Value, orientation.Degrees, DateTimeOffset.UtcNow);
}
