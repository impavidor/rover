using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Failures;

public class DuplicateTilePositionFailure : Failure
{
    public DuplicateTilePositionFailure(Position position)
        : base($"a tile at position ({position.X}, {position.Y}) already exists.") { }
}
