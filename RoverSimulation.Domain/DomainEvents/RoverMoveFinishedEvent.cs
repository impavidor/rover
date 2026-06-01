using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.DomainEvents;

public sealed record RoverMoveFinishedEvent(
    Guid Id,
    Guid SimulationId,
    string RoverId,
    int X,
    int Y,
    DateTimeOffset OccurredAt) : IDomainEvent
{
    public const string EventType = "simulation.rover_move_finished";
    public string Type => EventType;

    public static RoverMoveFinishedEvent For(SimulationId simulationId, RoverId roverId, int x, int y) =>
        new(Guid.NewGuid(), simulationId.Value, roverId.Value, x, y, DateTimeOffset.UtcNow);
}
