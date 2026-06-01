namespace RoverSimulation.Common;

public class MissingParameterFailure : Failure
{
    public string ParameterName { get; }

    public MissingParameterFailure(string parameterName)
        : base($"{parameterName} is required")
    {
        ParameterName = parameterName;
    }
}
