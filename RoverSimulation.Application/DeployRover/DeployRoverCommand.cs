using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.DeployRover;

public class DeployRoverCommand
{
    public string Id { get; }
    public int X { get; }
    public int Y { get; }
    public DeployRoverOrientation Orientation { get; }

    private DeployRoverCommand(string id, int x, int y, DeployRoverOrientation orientation)
    {
        Id = id;
        X = x;
        Y = y;
        Orientation = orientation;
    }

    public static Result<DeployRoverCommand, Failure> Create(string? id, string? x, string? y, string? orientation)
    {
        var idResult = Result.Success<string?, Failure>(id)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(id)))
            .Map(v => v!);

        var xResult = Result.Success<string?, Failure>(x)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(x)))
            .Ensure(v => int.TryParse(v, out _), new InvalidParameterFailure(nameof(x), "must be a valid integer"))
            .Map(v => int.Parse(v!));

        var yResult = Result.Success<string?, Failure>(y)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(y)))
            .Ensure(v => int.TryParse(v, out _), new InvalidParameterFailure(nameof(y), "must be a valid integer"))
            .Map(v => int.Parse(v!));

        var orientationResult = Result.Success<string?, Failure>(orientation)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(orientation)))
            .Ensure(v => Enum.TryParse<DeployRoverOrientation>(v, out _), new InvalidParameterFailure(nameof(orientation), "must be one of N, S, E, W"))
            .Map(v => Enum.Parse<DeployRoverOrientation>(v!));

        return Result.Combine(
                idResult.Map(_ => Empty.Value),
                xResult.Map(_ => Empty.Value),
                yResult.Map(_ => Empty.Value),
                orientationResult.Map(_ => Empty.Value))
            .Map(_ => new DeployRoverCommand(idResult.Value, xResult.Value, yResult.Value, orientationResult.Value));
    }
}
