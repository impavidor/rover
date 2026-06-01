using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Tests.Fakes;

namespace RoverSimulation.Domain.Tests.RoverActions;

[TestFixture]
public class PathCalculatorTests
{
    [Test]
    public void CalculateNextTile_WhenNewPositionIsNegative_ExpectedFailure()
    {
        var engine = new FakeSimulationEngine();
        var tile = new BasicTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value);
        var sut = new PathCalculator();

        var result = sut.CalculateNextTile(engine, tile, Direction.South());

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void CalculateNextTile_WhenTileDoesNotExist_ExpectedFailure()
    {
        var engine = new FakeSimulationEngine();
        var tile = new BasicTile(new TileId(Guid.NewGuid()), Position.Create(1, 1).Value);
        var sut = new PathCalculator();

        var result = sut.CalculateNextTile(engine, tile, Direction.South());

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void CalculateNextTile_WhenTileExists_ExpectedSuccess()
    {
        var nextTile = new BasicTile(new TileId(Guid.NewGuid()), Position.Create(1, 0).Value);
        var engine = new FakeSimulationEngine();
        engine.Tiles.Add(nextTile);
        var tile = new BasicTile(new TileId(Guid.NewGuid()), Position.Create(1, 1).Value);
        var sut = new PathCalculator();

        var result = sut.CalculateNextTile(engine, tile, Direction.South());

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo(nextTile));
        });
    }
}
