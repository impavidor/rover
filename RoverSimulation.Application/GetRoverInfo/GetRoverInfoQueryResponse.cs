namespace RoverSimulation.Application.GetRoverInfo;

public class GetRoverInfoQueryResponse
{
    public int X { get; }
    public int Y { get; }
    public string Orientation { get; }

    public GetRoverInfoQueryResponse(int x, int y, string orientation)
    {
        X = x;
        Y = y;
        Orientation = orientation;
    }

    public override string ToString() => $"{X} {Y} {Orientation}";
}