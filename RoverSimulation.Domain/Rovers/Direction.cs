using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Rovers;

public record Direction : ValueObject
{
    public int Degrees { get; }

    private Direction(int degrees) => Degrees = degrees;

    public static Result<Direction, Failure> Create(int degrees) =>
        Result.Success<int, Failure>(degrees)
            .Ensure(v => v is >= 0 and <= 360, new InvalidParameterFailure(nameof(degrees), "must be between 0 and 360"))
            .Map(v => new Direction(v));

    public static Direction North() => new(0);
    public static Direction East()  => new(90);
    public static Direction South() => new(180);
    public static Direction West()  => new(270);

    public Direction Rotate(Rotation rotation, RotationDirection direction) =>
        direction == RotationDirection.Right
            ? new((Degrees + rotation.Degrees) % 360)
            : new((Degrees + 360 - rotation.Degrees % 360) % 360);

    public override string ToString() => Degrees switch
    {
        0   => "N",
        90  => "E",
        180 => "S",
        270 => "W",
        _   => $"{Degrees}"
    };
}
