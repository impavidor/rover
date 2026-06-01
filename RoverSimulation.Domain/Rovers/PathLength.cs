using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Simulations;

public record PathLength : ValueObject
{
    public int Value { get; }

    private PathLength(int value)
    {
        Value = value;
    }

    public static Result<PathLength, Failure> Create(int tiles) =>
        Result.Success<int, Failure>(tiles)
            .Ensure(v => v > 0, new InvalidParameterFailure(nameof(tiles), "must be greater than 0"))
            .Map(v => new PathLength(v));
}
