using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.MoveRover;

public class TurnLeftActionFactory : IRoverActionFactory
{
    public bool Accepts(IMovementToken token) => token is TurnLeftToken;

    public Result<IRoverAction, Failure> Create(RoverId roverId, IMovementToken token) =>
        Result.Success<IRoverAction, Failure>(new RotateRoverAction(roverId, Rotation.Quarter, RotationDirection.Left));
}
