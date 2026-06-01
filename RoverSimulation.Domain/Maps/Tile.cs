using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Rovers;
using DomainEntity = RoverSimulation.Common.Domain.Entity<RoverSimulation.Domain.Maps.TileId>;

namespace RoverSimulation.Domain.Maps;


internal abstract class Tile(TileId id, Position position, int capacity, Terrain terrain) : DomainEntity(id), ITile

{
    private readonly HashSet<RoverId> _spots = [];

    public Position Position { get; } = position;
    public int Capacity { get; } = capacity;
    public Terrain Terrain { get; } = terrain;
    public IReadOnlyList<RoverId> Spots => [.. _spots];

    public bool CanAddRover(RoverId roverId) =>
        _spots.Contains(roverId) || _spots.Count < Capacity;

    public Result<Empty, Failure> AddRover(RoverId roverId)
    {
        if (!CanAddRover(roverId))
            return Result.Failure<Empty, Failure>(new TileFullFailure(Position));

        _spots.Add(roverId);
        return Result.Success<Empty, Failure>(Empty.Value);
    }

    public void RemoveRover(RoverId roverId) => _spots.Remove(roverId);
}
