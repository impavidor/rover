using RoverSimulation.Domain.RoverActions;

namespace RoverSimulation.Domain.Simulations;

internal class SimulationFactory(IEnumerable<IRoverActionHandler> actionHandlers) : ISimulationFactory
{
    public ISimulation Create(SimulationSettings settings) =>
        new Simulation(new SimulationId(Guid.NewGuid()), settings, actionHandlers);
}
