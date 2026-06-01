using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Rovers;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Maps;

public record Position : ValueObject
{
    public int X { get; }
    public int Y { get; }

    private Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static Result<Position, Failure> Create(int x, int y)
    {
        var xResult = Result.Success<int, Failure>(x)
            .Ensure(v => v >= 0, new InvalidParameterFailure(nameof(x), "must be a positive integer"));

        var yResult = Result.Success<int, Failure>(y)
            .Ensure(v => v >= 0, new InvalidParameterFailure(nameof(y), "must be a positive integer"));

        return Result.Combine(xResult, yResult)
            .Map(_ => new Position(x, y));
    }

    public Result<Position, Failure> CreateNext(Direction direction)
    {
        var (dx, dy) = direction.Degrees switch
        {
            < 45 or >= 315 => (0, 1),
            >= 45 and < 135 => (1, 0),
            < 225 => (0, -1),
            _ => (-1, 0)
        };
        return Create(X + dx, Y + dy);
    }
}
