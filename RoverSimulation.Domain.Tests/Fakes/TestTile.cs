using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Fakes;

internal class TestTile(TileId id, Position position, Terrain terrain, int capacity = 1)
    : Tile(id, position, capacity, terrain);
