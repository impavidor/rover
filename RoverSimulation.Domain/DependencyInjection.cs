using Microsoft.Extensions.DependencyInjection;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services) =>
        services
            .AddSingleton<IPathValidator, PathValidator>()
            .AddSingleton<IPathCalculator, PathCalculator>()
            .AddSingleton<IRoverActionHandler, MoveRoverActionHandler>()
            .AddSingleton<IRoverActionHandler, RotateRoverActionHandler>()
            .AddSingleton<ISimulationFactory, SimulationFactory>();
}
