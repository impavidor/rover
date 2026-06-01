namespace RoverSimulation.Domain.Maps;

internal class BasicTile(TileId id, Position position)
    : Tile(id, position, DefaultCapacity, Terrain.Flat)
{
    private const int DefaultCapacity = 1;
}
