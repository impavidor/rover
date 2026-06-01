using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;

namespace RoverSimulation.Application.MoveRover;

public interface IMovementListTokenizer
{
    Result<IEnumerable<IMovementToken>, Failure> Tokenize(string movementList);
}
