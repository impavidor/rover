using Microsoft.Extensions.Logging;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;

namespace RoverSimulation.Infrastructure;

public class DomainEventPublisher(ILogger<DomainEventPublisher> logger) : IDomainEventPublisher
{
    public Task PublishAsync(IReadOnlyList<IDomainEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            Console.WriteLine($"Domain event published: {domainEvent.GetType().Name}");
            logger.LogInformation("Domain event published: {EventType}", domainEvent.GetType().Name);
        }

        return Task.CompletedTask;
    }
}
