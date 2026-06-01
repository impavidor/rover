namespace RoverSimulation.Common;

public readonly struct Empty
{
    public static readonly Empty Value = new();

    public override string ToString() => "Command Executed Successfully";
}
