using RoverSimulation.Common;

namespace RoverSimulation.Console;

public interface IMapResult
{
    string MapSuccess(object? value);
    string MapFailure(Failure failure);
}
