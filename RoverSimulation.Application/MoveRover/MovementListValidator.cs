using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.MoveRover;

public class MovementListValidator : IMovementListValidator
{
    public Result<Empty, Failure> Validate(string movementList) =>
        Regex.IsMatch(movementList, @"^[LRM]+$")
            ? Result.Success<Empty, Failure>(Empty.Value)
            : Result.Failure<Empty, Failure>(new Failure("Movement list contains invalid characters. Only 'L', 'R', 'M' are allowed."));
}
