using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal interface IPathCalculator
{
    Result<ITile, Failure> CalculateNextTile(ISimulationEngine simulation, ITile current, Direction direction);
}
