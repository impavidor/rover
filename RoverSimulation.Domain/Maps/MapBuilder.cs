using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;

namespace RoverSimulation.Domain.Maps;

public class MapBuilder
{
    private readonly Dictionary<Position, Tile> _tiles = [];

    public Result<MapBuilder, Failure> AddBasicTile(Position position)
    {
        if (_tiles.ContainsKey(position))
            return Result.Failure<MapBuilder, Failure>(new DuplicateTilePositionFailure(position));

        _tiles[position] = new BasicTile(new TileId(Guid.NewGuid()), position);
        return Result.Success<MapBuilder, Failure>(this);
    }

    public Map Build() => new(_tiles);
}
