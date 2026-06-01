using RoverSimulation.Common.Domain;

namespace RoverSimulation.Common;

public interface IDomainEventPublisher
{
    Task PublishAsync(IReadOnlyList<IDomainEvent> domainEvents);
}
