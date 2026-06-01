using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;

namespace RoverSimulation.Application.MoveRover;

public class MovementListTokenizer : IMovementListTokenizer
{
    public Result<IEnumerable<IMovementToken>, Failure> Tokenize(string movementList)
    {
        var tokens = new List<IMovementToken>();
        var i = 0;
        while (i < movementList.Length)
        {
            var c = movementList[i++];
            IMovementToken token = c switch
            {
                'M' => new MoveForwardToken(),
                'L' => new TurnLeftToken(),
                'R' => new TurnRightToken(),
                _ => throw new InvalidOperationException($"Unexpected character '{c}'.")
            };
            tokens.Add(token);
        }

        return Result.Success<IEnumerable<IMovementToken>, Failure>(tokens);
    }
}
