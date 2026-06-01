using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Fakes;

internal class TestRover(RoverId id, Direction orientation, IEnumerable<Capability> capabilities, IEnumerable<Terrain> handledTerrains)
    : Rover(id, orientation, capabilities, handledTerrains);
