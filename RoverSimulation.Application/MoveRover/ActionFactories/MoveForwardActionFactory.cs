using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Application.MoveRover;

public class MoveForwardActionFactory(ISimulationProvider simulationProvider) : IRoverActionFactory
{
    private const int MinimumForward = 1;
    public bool Accepts(IMovementToken token) => token is MoveForwardToken;

    public Result<IRoverAction, Failure> Create(RoverId roverId, IMovementToken token)
    {
        var orientation = simulationProvider.Simulation.GetRoverOrientation(roverId);
        if (orientation.HasNoValue)
            return Result.Failure<IRoverAction, Failure>(new RoverNotDeployedFailure(roverId));

        var varPathRes = PathLength.Create(MinimumForward);
        if (varPathRes.IsFailure)
            return varPathRes.Error;

        return Result.Success<IRoverAction, Failure>(
            new MoveRoverAction(roverId, varPathRes.Value, orientation.Value));
    }
}
