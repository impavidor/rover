using CSharpFunctionalExtensions;
using RoverSimulation.Application.MoveRover.Tokens;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.MoveRover;

public class MoveRoverNotationCommandHandler(
    ISimulationProvider simulationProvider,
    IEnumerable<IRoverActionFactory> actionFactories,
    IMovementListValidator movementListValidator,
    IMovementListTokenizer movementListTokenizer) : ICommandHandler<MoveRoverNotationCommand>
{
    public Task<Result<Empty, Failure>> Handle(MoveRoverNotationCommand command)
    {
        var simulation = simulationProvider.Simulation;
        var roverId = new RoverId(command.RoverId);

        if (!simulation.IsDeployd(roverId))
            return Task.FromResult(Result.Failure<Empty, Failure>(new RoverNotDeployedFailure(roverId)));

        var validationResult = movementListValidator.Validate(command.MovementsList);
        if (validationResult.IsFailure)
            return Task.FromResult(validationResult);

        var tokenizerResult = movementListTokenizer.Tokenize(command.MovementsList);
        if (tokenizerResult.IsFailure)
            return Task.FromResult(Result.Failure<Empty, Failure>(tokenizerResult.Error));


        foreach (var token in tokenizerResult.Value)
        {
            var actionResult = CreateRoverAction(roverId, token);
            if (actionResult.IsFailure)
                return Task.FromResult(Result.Failure<Empty, Failure>(actionResult.Error));

            var result = simulation.ApplyRoverAction(actionResult.Value);
            if (result.IsFailure)
                return Task.FromResult(result);
        }

        return Task.FromResult(Result.Success<Empty, Failure>(Empty.Value));
    }

    private Result<IRoverAction, Failure> CreateRoverAction(RoverId roverId, IMovementToken token)
    {
        var factory = actionFactories.SingleOrDefault(f => f.Accepts(token))
            ?? throw new InvalidOperationException($"No action factory accepts token '{token.GetType().Name}'.");

        return factory.Create(roverId, token);
    }
}
