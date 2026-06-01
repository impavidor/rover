using RoverSimulation.Common;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Failures;

public class RoverAlreadyOnTileFailure(RoverId roverId)
    : Failure($"Rover '{roverId.Value}' is already on this tile.");
