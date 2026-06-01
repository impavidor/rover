using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.MoveRover;

public class MoveRoverNotationCommand
{
    public string RoverId { get; }
    public string MovementsList { get; }

    private MoveRoverNotationCommand(string id, string movementTypeList)
    {
        RoverId = id;
        MovementsList = movementTypeList;
    }

    public static Result<MoveRoverNotationCommand, Failure> Create(string? id, string? movementTypeList)
    {
        var idResult = Result.Success<string?, Failure>(id)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(id)))
            .Map(v => v!);

        var movementTypeResult = Result.Success<string?, Failure>(movementTypeList)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(movementTypeList)))
            .Map(v => v!);

        return Result.Combine(idResult.Map(_ => Empty.Value), movementTypeResult.Map(_ => Empty.Value))
            .Map(_ => new MoveRoverNotationCommand(idResult.Value, movementTypeResult.Value));
    }
}
