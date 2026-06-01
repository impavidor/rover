using RoverSimulation.Common;

namespace RoverSimulation.Console;

public class MapResultConsole : IMapResult
{
    public string MapSuccess(object? value) => value == null ? "Command Executed Successfully" : value.ToString() ?? "";

    public string MapFailure(Failure failure) => failure.Message;
}
