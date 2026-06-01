using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.DomainEvents;

public sealed record SimulationMapCreatedEvent(
    Guid Id,
    Guid SimulationId,
    int TileCount,
    DateTimeOffset OccurredAt) : IDomainEvent
{
    public const string EventType = "simulation.map_created";
    public string Type => EventType;

    public static SimulationMapCreatedEvent For(SimulationId simulationId, int tileCount) =>
        new(Guid.NewGuid(), simulationId.Value, tileCount, DateTimeOffset.UtcNow);
}
