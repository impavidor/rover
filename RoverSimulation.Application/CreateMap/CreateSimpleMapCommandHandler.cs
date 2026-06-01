using CSharpFunctionalExtensions;
using RoverSimulation.Common;

namespace RoverSimulation.Application.CreateMap;

public class CreateSimpleMapCommandHandler : ICommandHandler<CreateSimpleMapCommand>
{
    private readonly ISimulationProvider _simulationProvider;
    private readonly ICreateSimpleMapFactory _mapFactory;

    public CreateSimpleMapCommandHandler(ISimulationProvider simulationProvider, ICreateSimpleMapFactory mapFactory)
    {
        _simulationProvider = simulationProvider;
        _mapFactory = mapFactory;
    }

    public Task<Result<Empty, Failure>> Handle(CreateSimpleMapCommand command)
    {
        return Task.FromResult(
            _mapFactory.Create(command.Width, command.Height)
                .Bind(_simulationProvider.Simulation.CreateMap));
    }
}
