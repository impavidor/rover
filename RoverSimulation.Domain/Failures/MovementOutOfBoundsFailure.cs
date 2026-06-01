using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Failures;

public class MovementOutOfBoundsFailure(Position from) : Failure($"No tile adjacent to '{from.X}, {from.Y}' in the movement direction.");
