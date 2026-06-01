using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using RoverSimulation.Application.CreateMap;
using RoverSimulation.Application.DeployRover;
using RoverSimulation.Application.GetRoverInfo;
using RoverSimulation.Application.MoveRover;
using RoverSimulation.Common;

namespace RoverSimulation.Console;

public class RoverConsoleController
{
    private readonly IMapResult _mapResult;
    private readonly ICommandHandler<CreateSimpleMapCommand> _createSimpleMapHandler;
    private readonly ICommandHandler<DeployRoverCommand> _deployRoverHandler;
    private readonly ICommandHandler<MoveRoverNotationCommand> _moveRoverNotationHandler;
    private readonly IQueryHandler<GetRoverInfoQuery, GetRoverInfoQueryResponse> _getRoverInfoHandler;
    private readonly ILogger<RoverConsoleController> _logger;

    public RoverConsoleController(
        IMapResult mapResult,
        ICommandHandler<CreateSimpleMapCommand> createSimpleMapHandler,
        ICommandHandler<DeployRoverCommand> deployRoverHandler,
        ICommandHandler<MoveRoverNotationCommand> moveRoverNotationHandler,
        IQueryHandler<GetRoverInfoQuery, GetRoverInfoQueryResponse> getRoverInfoHandler,
        ILogger<RoverConsoleController> logger)
    {
        _mapResult = mapResult;
        _createSimpleMapHandler = createSimpleMapHandler;
        _deployRoverHandler = deployRoverHandler;
        _moveRoverNotationHandler = moveRoverNotationHandler;
        _getRoverInfoHandler = getRoverInfoHandler;
        _logger = logger;
    }

    public async Task<string> CreateSimpleMap(string? width, string? height)
    {
        _logger.LogInformation("CreateSimpleMap called with width={Width}, height={Height}", width, height);
        try
        {
            return await CreateSimpleMapCommand.Create(width, height)
                .Bind(_createSimpleMapHandler.Handle)
                .Match(r => _mapResult.MapSuccess(r), _mapResult.MapFailure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return "An unexpected error occurred";
        }
    }

    public async Task<string> DeployRover(string? id, string? x, string? y, string? orientation)
    {
        _logger.LogInformation("DeployRover called with id={Id}, x={X}, y={Y}, orientation={Orientation}", id, x, y, orientation);
        try
        {
            return await DeployRoverCommand.Create(id, x, y, orientation)
                .Bind(_deployRoverHandler.Handle)
                .Match(r => _mapResult.MapSuccess(r), _mapResult.MapFailure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return "An unexpected error occurred";
        }
    }

    public async Task<string> MoveRoverNotation(string? id, string? movementType)
    {
        _logger.LogInformation("MoveRoverNotation called with id={Id}, movementType={MovementType}", id, movementType);
        try
        {
            return await MoveRoverNotationCommand.Create(id, movementType)
                .Bind(_moveRoverNotationHandler.Handle)
                .Match(r => _mapResult.MapSuccess(r), _mapResult.MapFailure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return "An unexpected error occurred";
        }
    }

    public async Task<string> GetRoverInfo(string? id)
    {
        _logger.LogInformation("GetRoverInfo called with id={Id}", id);
        try
        {
            return await GetRoverInfoQuery.Create(id)
                .Bind(q => _getRoverInfoHandler.Handle(q))
                .Match(r => _mapResult.MapSuccess(r), _mapResult.MapFailure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return "An unexpected error occurred";
        }
    }
}
