using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.DomainEvents;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.RoverActions;

internal class RotateRoverActionHandler : IRoverActionHandler
{
    public bool Accepts(IRoverAction action) => action is RotateRoverAction;

    public Result<Empty, Failure> Handle(IRoverAction action, ISimulationEngine simulation)
        => Handle((RotateRoverAction)action, simulation);

    private Result<Empty, Failure> Handle(RotateRoverAction action, ISimulationEngine simulation)
    {
        var roverResult = simulation.GetRover(action.RoverId);
        if (roverResult.HasNoValue)
            return Result.Failure<Empty, Failure>(new RoverNotDeployedFailure(action.RoverId));

        var rover = roverResult.Value;

        var capability = action.RotationDirection == RotationDirection.Right ? Capability.TurnRight : Capability.TurnLeft;
        if (!rover.CanDo(capability))
            return Result.Failure<Empty, Failure>(new RoverCantDoActionFailure(rover.Id, capability));

        var newOrientation = rover.Orientation.Rotate(action.Rotation, action.RotationDirection);
        return simulation.ChangeRoverOrientation(rover.Id, newOrientation);
    }
}
