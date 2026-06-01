namespace RoverSimulation.Common;

public class InvalidParameterFailure : Failure
{
    public string ParameterName { get; }

    public InvalidParameterFailure(string parameterName, string reason)
        : base($"{parameterName} is invalid: {reason}")
    {
        ParameterName = parameterName;
    }
}
