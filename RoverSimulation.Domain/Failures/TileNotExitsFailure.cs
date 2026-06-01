using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Failures;

public class TileNotExitsFailure(TileId tileId) : Failure($"Tile '{tileId.Value}' is not present on the map.");
