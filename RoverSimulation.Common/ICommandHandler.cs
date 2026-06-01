using CSharpFunctionalExtensions;

namespace RoverSimulation.Common;

public interface ICommandHandler<TCommand>
{
    Task<Result<Empty, Failure>> Handle(
        TCommand command);
}
