using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Application;

public interface ISimulationProvider
{
    ISimulation Simulation { get; }
}
