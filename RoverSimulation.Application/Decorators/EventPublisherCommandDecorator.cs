using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.Decorators;

public class EventPublisherCommandDecorator<TCommand>(
    ICommandHandler<TCommand> inner,
    IDomainEventPublisher publisher,
    ISimulationProvider simulationProvider) : ICommandHandler<TCommand>
{
    public async Task<Result<Empty, Failure>> Handle(TCommand command)
    {
        var result = await inner.Handle(command);

        if (result.IsSuccess)
        {
            var events = simulationProvider.Simulation.DomainEvents;
            await publisher.PublishAsync(events);
            simulationProvider.Simulation.ClearDomainEvents();
        }

        return result;
    }
}
