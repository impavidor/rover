using CSharpFunctionalExtensions;

namespace RoverSimulation.Common;

public class Failure : ICombine
{
    public string Message { get; }

    public Failure(string message)
    {
        Message = message;
    }

    public ICombine Combine(ICombine value)
    {
        var other = (Failure)value;
        return new Failure($"{Message}; {other.Message}");
    }
}
