using CSharpFunctionalExtensions;
using RoverSimulation.Application.ApplicationFailures;
using RoverSimulation.Common;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.GetRoverInfo;

public class GetRoverInfoQueryHandler : IQueryHandler<GetRoverInfoQuery, GetRoverInfoQueryResponse>
{
    private readonly ISimulationProvider _simulationProvider;

    public GetRoverInfoQueryHandler(ISimulationProvider simulationProvider)
    {
        _simulationProvider = simulationProvider;
    }

    public Task<Result<GetRoverInfoQueryResponse, Failure>> Handle(
        GetRoverInfoQuery query,
        CancellationToken cancellationToken = default)
    {
        var roverId = new RoverId(query.Id);
        var simulation = _simulationProvider.Simulation;
        var notFound = new RoverNotFoundFailure(query.Id);

        var orientationResult = simulation.GetRoverOrientation(roverId);
        if (orientationResult.HasNoValue)
            return Task.FromResult(Result.Failure<GetRoverInfoQueryResponse, Failure>(notFound));

        var positionResult = simulation.GetRoverPosition(roverId);
        if (positionResult.HasNoValue)
            return Task.FromResult(Result.Failure<GetRoverInfoQueryResponse, Failure>(notFound));

        var response = new GetRoverInfoQueryResponse(
            positionResult.Value.X,
            positionResult.Value.Y,
            orientationResult.Value.ToString());

        return Task.FromResult(Result.Success<GetRoverInfoQueryResponse, Failure>(response));
    }
}
