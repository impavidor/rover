using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Tests.Maps;

[TestFixture]
public class MapBuilderTests
{
    [Test]
    public void Build_WhenOneTileAdded_ShouldContainTileAtThatPosition()
    {
        var position = Position.Create(1, 2).Value;
        var map = new MapBuilder()
            .AddBasicTile(position).Value
            .Build();

        var tile = map.GetTileAt(position);

        Assert.Multiple(() =>
        {
            Assert.That(tile.HasValue, Is.True);
            Assert.That(tile.Value.Position, Is.EqualTo(position));
        });
    }

    [Test]
    public void AddBasicTile_WhenPositionAlreadyExists_ShouldFail()
    {
        var position = Position.Create(0, 0).Value;
        var builder = new MapBuilder();
        builder.AddBasicTile(position);

        var result = builder.AddBasicTile(position);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void Build_WhenMultipleTilesAdded_ShouldContainAllTilesAtTheirPositions()
    {
        var positions = new[]
        {
            Position.Create(0, 0).Value,
            Position.Create(1, 0).Value,
            Position.Create(2, 0).Value,
        };

        var builder = new MapBuilder();
        foreach (var position in positions)
            builder.AddBasicTile(position);

        var map = builder.Build();

        Assert.That(map.TileCount, Is.EqualTo(3));
        Assert.Multiple(() =>
        {
            foreach (var position in positions)
                Assert.That(map.GetTileAt(position).HasValue, Is.True);
        });
    }
}
