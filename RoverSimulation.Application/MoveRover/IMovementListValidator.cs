using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.MoveRover;

public interface IMovementListValidator
{
    Result<Empty, Failure> Validate(string movementList);
}
