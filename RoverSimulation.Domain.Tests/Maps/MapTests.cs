using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Maps;

[TestFixture]
public class MapTests
{
    private static readonly Position TilePosition = Position.Create(1, 2).Value;
    private static readonly Position EmptyPosition = Position.Create(3, 4).Value;

    private Map _map = null!;

    [SetUp]
    public void SetUp() =>
        _map = new MapBuilder()
            .AddBasicTile(TilePosition).Value
            .Build();

    [Test]
    public void GetTileAt_WhenTileExists_ShouldReturnTile()
    {
        var tile = _map.GetTileAt(TilePosition);

        Assert.Multiple(() =>
        {
            Assert.That(tile.HasValue, Is.True);
            Assert.That(tile.Value.Position, Is.EqualTo(TilePosition));
        });
    }

    [Test]
    public void GetTileAt_WhenTileDoesNotExist_ShouldReturnNoValue()
    {
        var tile = _map.GetTileAt(EmptyPosition);

        Assert.That(tile.HasValue, Is.False);
    }

    [Test]
    public void GetTileById_WhenTileExists_ShouldReturnTile()
    {
        var id = _map.GetTileAt(TilePosition).Value.Id;

        var tile = _map.GetTileById(id);

        Assert.Multiple(() =>
        {
            Assert.That(tile.HasValue, Is.True);
            Assert.That(tile.Value.Id, Is.EqualTo(id));
        });
    }

    [Test]
    public void GetTileById_WhenTileDoesNotExist_ShouldReturnNoValue()
    {
        var tile = _map.GetTileById(new TileId(Guid.NewGuid()));

        Assert.That(tile.HasValue, Is.False);
    }

    [Test]
    public void Map_WhenCreatedWithNoTiles_ShouldHaveZeroTileCount()
    {
        var map = new MapBuilder().Build();

        Assert.That(map.TileCount, Is.EqualTo(0));
    }

    [Test]
    public void Map_WhenCreated_ShouldHaveNorthOrientation()
    {
        var map = new MapBuilder().Build();

        Assert.That(map.Orientation, Is.EqualTo(Direction.North()));
    }
}
