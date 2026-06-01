using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Rovers;

internal class BasicRover(RoverId id, Direction orientation)
    : Rover(id, orientation, [Capability.TurnLeft, Capability.TurnRight, Capability.MoveForward], [Terrain.Flat]);
