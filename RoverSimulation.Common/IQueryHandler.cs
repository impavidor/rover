using CSharpFunctionalExtensions;

namespace RoverSimulation.Common;

public interface IQueryHandler<TQuery, TResult>
{
    Task<Result<TResult, Failure>> Handle(
        TQuery query,
        CancellationToken cancellationToken = default);
}
