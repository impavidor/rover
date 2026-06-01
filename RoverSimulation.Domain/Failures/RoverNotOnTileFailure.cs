using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Failures;

public class RoverNotOnTileFailure(RoverId roverId, Position position)
    : Failure($"Rover '{roverId.Value}' is not on tile '{position.X}, {position.Y}'.");
