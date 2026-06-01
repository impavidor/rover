namespace RoverSimulation.Domain.Simulations;

public interface ISimulationFactory
{
    ISimulation Create(SimulationSettings settings);
}
