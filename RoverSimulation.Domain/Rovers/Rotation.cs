using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Rovers;

public record Rotation : ValueObject
{
    public int Degrees { get; }

    private Rotation(int degrees)
    {
        Degrees = degrees;
    }

    public static Result<Rotation, Failure> Create(int angle) =>
        Result.Success<int, Failure>(angle)
            .Ensure(v => v is >= 0 and <= 360, new InvalidParameterFailure(nameof(angle), "must be between 0 and 360"))
            .Map(v => new Rotation(v));

    public static Rotation Zero { get; } = new(0);
    public static Rotation Quarter { get; } = new(90);
    public static Rotation Half { get; } = new(180);
    public static Rotation ThreeQuarters { get; } = new(270);
}
