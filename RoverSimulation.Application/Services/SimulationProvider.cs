using Microsoft.Extensions.Options;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Application;

public class SimulationProvider : ISimulationProvider
{
    public SimulationProvider(IOptions<SimulationOptions> options, ISimulationFactory factory)
    {
        var settings = new SimulationSettings(options.Value.MaxDeployedRovers);
        Simulation = factory.Create(settings);
    }

    public ISimulation Simulation { get; }
}
