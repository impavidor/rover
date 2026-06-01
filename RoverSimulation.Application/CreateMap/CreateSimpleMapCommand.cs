using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.CreateMap;

public class CreateSimpleMapCommand
{
    public int Width { get; }
    public int Height { get; }

    private CreateSimpleMapCommand(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public static Result<CreateSimpleMapCommand, Failure> Create(string? width, string? height)
    {
        var widthResult = Result.Success<string?, Failure>(width)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(width)))
            .Ensure(v => int.TryParse(v, out _), new InvalidParameterFailure(nameof(width), "must be a valid integer"))
            .Map(v => int.Parse(v!));

        var heightResult = Result.Success<string?, Failure>(height)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(height)))
            .Ensure(v => int.TryParse(v, out _), new InvalidParameterFailure(nameof(height), "must be a valid integer"))
            .Map(v => int.Parse(v!));

        return Result.Combine(widthResult, heightResult)
            .Map(_ => new CreateSimpleMapCommand(widthResult.Value, heightResult.Value));
    }
}
