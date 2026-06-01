using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Maps;

public interface ITile
{
    TileId Id { get; }
    Position Position { get; }
    int Capacity { get; }
    Terrain Terrain { get; }
    bool CanAddRover(RoverId roverId);
}
