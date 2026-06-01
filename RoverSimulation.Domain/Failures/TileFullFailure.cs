using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Failures;

public class TileFullFailure(Position tilePostion)
    : Failure($"Tile '{tilePostion.X}, {tilePostion.Y}' has no available spots.");
