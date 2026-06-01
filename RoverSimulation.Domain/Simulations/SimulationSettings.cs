using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Simulations;

public record SimulationSettings : ValueObject
{
    public int MaxDeployedRovers { get; }

    public SimulationSettings(int maxDeployedRovers)
    {
        MaxDeployedRovers = maxDeployedRovers;
    }
}
