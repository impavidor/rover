using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.DeployRover;

public class DeployRoverCommandHandler(ISimulationProvider simulationProvider) : ICommandHandler<DeployRoverCommand>
{
    public Task<Result<Empty, Failure>> Handle(DeployRoverCommand command)
    {
        return Task.FromResult(Position.Create(command.X, command.Y)
            .Bind(position => simulationProvider.Simulation.DeployBasicRover(new RoverId(command.Id), MapOrientation(command.Orientation), position)));
    }

    private Direction MapOrientation(DeployRoverOrientation o) => o switch
    {
        DeployRoverOrientation.N => Direction.North(),
        DeployRoverOrientation.S => Direction.South(),
        DeployRoverOrientation.E => Direction.East(),
        DeployRoverOrientation.W => Direction.West(),
        _ => throw new ArgumentOutOfRangeException(nameof(o), o, null)
    };
}
