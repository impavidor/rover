using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.GetRoverInfo;

public class GetRoverInfoQuery
{
    public string Id { get; }

    private GetRoverInfoQuery(string id)
    {
        Id = id;
    }

    public static Result<GetRoverInfoQuery, Failure> Create(string? id)
    {
        return Result.Success<string?, Failure>(id)
            .Ensure(v => !string.IsNullOrWhiteSpace(v), new MissingParameterFailure(nameof(id)))
            .Map(v => new GetRoverInfoQuery(v!));
    }
}
