using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.MoveRover;

public interface IRoverActionFactory
{
    bool Accepts(IMovementToken token);
    Result<IRoverAction, Failure> Create(RoverId roverId, IMovementToken token);
}
