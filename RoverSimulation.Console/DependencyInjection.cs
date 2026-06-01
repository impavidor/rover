using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RoverSimulation.Application;
using RoverSimulation.Application.CreateMap;
using RoverSimulation.Application.Decorators;
using RoverSimulation.Application.DeployRover;
using RoverSimulation.Application.GetRoverInfo;
using RoverSimulation.Application.MoveRover;
using RoverSimulation.Common;
using RoverSimulation.Domain;
using RoverSimulation.Domain.Simulations;
using RoverSimulation.Infrastructure;

namespace RoverSimulation.Console;

public static class DependencyInjection
{
    public static IServiceCollection AddRoverSimulation(this IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddOptions<SimulationOptions>();
        if (configuration is not null)
            services.Configure<SimulationOptions>(configuration.GetSection(SimulationOptions.SectionName));

        return services
            .AddLogging()
            .AddSingleton<ICreateSimpleMapFactory, CreateSimpleMapFactory>()
            .AddSingleton<IMapResult, MapResultConsole>()
            .AddSingleton<ISimulationProvider, SimulationProvider>()
            .AddSingleton<IDomainEventPublisher, DomainEventPublisher>()
            .AddSingleton<ICommandHandler<CreateSimpleMapCommand>, CreateSimpleMapCommandHandler>()
            .AddSingleton<ICommandHandler<DeployRoverCommand>, DeployRoverCommandHandler>()
            .AddSingleton<IMovementListValidator, MovementListValidator>()
            .AddSingleton<IMovementListTokenizer, MovementListTokenizer>()
            .AddSingleton<IRoverActionFactory, TurnRightActionFactory>()
            .AddSingleton<IRoverActionFactory, TurnLeftActionFactory>()
            .AddSingleton<IRoverActionFactory, MoveForwardActionFactory>()
            .AddDomainServices()
            .AddSingleton<ICommandHandler<MoveRoverNotationCommand>, MoveRoverNotationCommandHandler>()
            .Decorate(typeof(ICommandHandler<>), typeof(EventPublisherCommandDecorator<>))
            .AddSingleton<IQueryHandler<GetRoverInfoQuery, GetRoverInfoQueryResponse>, GetRoverInfoQueryHandler>()
            .AddSingleton<RoverConsoleController>();
    }
}
