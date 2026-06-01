using CSharpFunctionalExtensions;
using RoverSimulation.Domain.Rovers;
using ValueObject = RoverSimulation.Common.Domain.ValueObject;

namespace RoverSimulation.Domain.Maps;

public record Map : ValueObject
{
    private readonly IReadOnlyDictionary<Position, Tile> _byPosition;
    private readonly Dictionary<TileId, Tile> _byId;

    public int TileCount => _byPosition.Count;
    public Direction Orientation { get; }

    internal Map(IReadOnlyDictionary<Position, Tile> tiles)
    {
        _byPosition = tiles;
        _byId = tiles.Values.ToDictionary(t => t.Id);
        Orientation = Direction.North();
    }

    internal Maybe<Tile> GetTileAt(Position position) =>
        _byPosition.TryGetValue(position, out var tile) ? tile : Maybe<Tile>.None;

    internal Maybe<Tile> GetTileById(TileId id) =>
        _byId.TryGetValue(id, out var tile) ? tile : Maybe<Tile>.None;
}
