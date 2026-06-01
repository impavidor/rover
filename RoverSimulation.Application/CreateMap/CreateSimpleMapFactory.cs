using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Application.CreateMap;

public class CreateSimpleMapFactory : ICreateSimpleMapFactory
{

    public Result<Map, Failure> Create(int width, int height)
    {
        if (width <= 0)
            return new InvalidParameterFailure(nameof(width), "must be a positive integer");

        if (height <= 0)
            return new InvalidParameterFailure(nameof(height), "must be a positive integer");

        var builder = new MapBuilder();

        for (var x = 0; x <= width; x++)
            for (var y = 0; y <= height; y++)
            {
                var positionResult = Position.Create(x, y)
                    .Bind(builder.AddBasicTile);

                if (positionResult.IsFailure)
                    return positionResult.Error;
            }

        return Result.Success<Map, Failure>(builder.Build());
    }
}
