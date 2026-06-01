using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Maps;

[TestFixture]
public class BasicTileTests
{
    private static readonly RoverId RoverOne = new("rover-1");
    private static readonly RoverId RoverTwo = new("rover-2");

    private BasicTile _tile = null!;

    [SetUp]
    public void SetUp() =>
        _tile = new BasicTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value);

    [Test]
    public void BasicTile_ShouldInitialize_WithCorrectIdAndPosition()
    {
        var id = new TileId(Guid.NewGuid());
        var position = Position.Create(2, 3).Value;

        var tile = new BasicTile(id, position);

        Assert.Multiple(() =>
        {
            Assert.That(tile.Id, Is.EqualTo(id));
            Assert.That(tile.Position, Is.EqualTo(position));
        });
    }

    [Test]
    public void BasicTile_ShouldInitialize_WithDefaultCapacityOfOne() =>
        Assert.That(_tile.Capacity, Is.EqualTo(1));

    [Test]
    public void BasicTile_ShouldInitialize_WithFlatTerrain() =>
        Assert.That(_tile.Terrain, Is.EqualTo(Terrain.Flat));

    [Test]
    public void AddRover_WhenTileIsEmpty_ShouldSucceedAndAllowRover()
    {
        Assert.That(_tile.CanAddRover(RoverOne), Is.True);

        var result = _tile.AddRover(RoverOne);

        Assert.That(result.IsSuccess, Is.True);
    }

    [Test]
    public void AddRover_WhenSameRoverAddedTwice_ShouldSucceedAndNotDuplicate()
    {
        _tile.AddRover(RoverOne);

        Assert.That(_tile.CanAddRover(RoverOne), Is.True);

        var result = _tile.AddRover(RoverOne);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(_tile.Spots, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public void AddRover_WhenTileIsFull_ShouldFailAndDisallowRover()
    {
        _tile.AddRover(RoverOne);

        Assert.That(_tile.CanAddRover(RoverTwo), Is.False);

        var result = _tile.AddRover(RoverTwo);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void RemoveRover_WhenTileIsEmpty_ShouldLeaveNoRovers()
    {
        _tile.RemoveRover(RoverOne);

        Assert.That(_tile.Spots, Is.Empty);
    }

    [Test]
    public void RemoveRover_WhenRemovingDifferentRover_ShouldLeaveOriginalRover()
    {
        _tile.AddRover(RoverOne);

        _tile.RemoveRover(RoverTwo);

        Assert.That(_tile.Spots, Is.EquivalentTo([RoverOne]));
    }

    [Test]
    public void RemoveRover_WhenRemovingAddedRover_ShouldLeaveNoRovers()
    {
        _tile.AddRover(RoverOne);

        _tile.RemoveRover(RoverOne);

        Assert.Multiple(() =>
        {
            Assert.That(_tile.Spots, Is.Empty);
            Assert.That(_tile.CanAddRover(RoverOne), Is.True);
        });
    }
}
