using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal interface IRoverActionHandler
{
    bool Accepts(IRoverAction action);
    Result<Empty, Failure> Handle(IRoverAction action, ISimulationEngine simulation);
}
