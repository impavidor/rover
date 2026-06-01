using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Tests.Fakes;

namespace RoverSimulation.Domain.Tests.RoverActions;

[TestFixture]
public class PathValidatorTests
{
    [Test]
    public void CanNavigateTile_GivenTerrainNotSupportedByRover_ExpectedFailure()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile = new TestTile(new TileId(Guid.NewGuid()), Position.Create(1, 1).Value, Terrain.Rock);
        var sut = new PathValidator();

        var result = sut.CanNavigateTile(rover, tile);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void CanNavigateTile_GivenTileIsFull_ExpectedFailure()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile = new TestTile(new TileId(Guid.NewGuid()), Position.Create(1, 1).Value, Terrain.Flat, capacity: 0);
        var sut = new PathValidator();

        var result = sut.CanNavigateTile(rover, tile);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void CanNavigateTile_GivenRoverCanNavigateTileAndTileHasCapacity_ExpectedSuccess()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile = new TestTile(new TileId(Guid.NewGuid()), Position.Create(1, 1).Value, Terrain.Flat);
        var sut = new PathValidator();

        var result = sut.CanNavigateTile(rover, tile);

        Assert.That(result.IsSuccess, Is.True);
    }
}
