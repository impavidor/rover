using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;
using RoverSimulation.Domain.Tests.Fakes;

namespace RoverSimulation.Domain.Tests.RoverActions;

[TestFixture]
public class MoveRoverActionHandlerTests
{
    private MoveRoverActionHandler _sut = null!;
    private FakeSimulationEngine _engine = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new MoveRoverActionHandler(new PathValidator(), new PathCalculator());
        _engine = new FakeSimulationEngine();
    }

    [Test]
    public void Accepts_GivenMoveRoverAction_ReturnsTrue()
    {
        var action = new MoveRoverAction(new RoverId("r1"), PathLength.Create(1).Value, Direction.North());

        Assert.That(_sut.Accepts(action), Is.True);
    }

    [Test]
    public void Accepts_GivenWrongAction_ReturnsFalse()
    {
        var action = new RotateRoverAction(new RoverId("r1"), Rotation.Quarter, RotationDirection.Right);

        Assert.That(_sut.Accepts(action), Is.False);
    }

    [Test]
    public void Handle_GivenRoverDoesNotExist_ExpectedFailure()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var action = new MoveRoverAction(rover.Id, PathLength.Create(1).Value, Direction.North());

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<RoverNotDeployedFailure>());
        });
    }

    [Test]
    public void Handle_GivenRoverCantPerformAction_ExpectedFailure()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveBackward], [Terrain.Flat]);
        var action = new MoveRoverAction(rover.Id, PathLength.Create(1).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<RoverCantDoActionFailure>());
        });
    }

    [Test]
    public void Handle_GivenPathGoinOutOfBound_ExpectedFailure()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var action = new MoveRoverAction(rover.Id, PathLength.Create(1).Value, Direction.North());

        _engine.GetRoverResult = Maybe<IRover>.From(rover);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<MovementOutOfBoundsFailure>());
        });
    }

    [Test]
    public void Handle_GivenTargetTileIsOccupied_ExpectedFailure()
    {
        var rover1 = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var rover2 = new TestRover(new RoverId("r2"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile00 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var tile01 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 1).Value, Terrain.Flat);
        tile01.AddRover(rover2.Id);

        var action = new MoveRoverAction(rover1.Id, PathLength.Create(1).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover1);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile00);
        _engine.Tiles.Add(tile01);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileFullFailure>());
        });
    }

    [Test]
    public void Handle_GivenValidMove_RoverIsMovedToExpectedTile()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile00 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var tile01 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 1).Value, Terrain.Flat);

        var action = new MoveRoverAction(rover.Id, PathLength.Create(1).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile00);
        _engine.Tiles.Add(tile01);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(_engine.TileChanges, Has.Count.EqualTo(1));
            Assert.That(_engine.TileChanges[0].RoverId, Is.EqualTo(rover.Id));
            Assert.That(_engine.TileChanges[0].From, Is.EqualTo(tile00.Id));
            Assert.That(_engine.TileChanges[0].To, Is.EqualTo(tile01.Id));
        });
    }

    [Test]
    public void Handle_GivenChangeRoverTileFails_SameFailureIsReturned()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile00 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var tile01 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 1).Value, Terrain.Flat);
        var expectedFailure = new Failure("tile change failed");

        var action = new MoveRoverAction(rover.Id, PathLength.Create(1).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile00);
        _engine.Tiles.Add(tile01);
        _engine.ChangeRoverTileResult = Result.Failure<Empty, Failure>(expectedFailure);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.SameAs(expectedFailure));
        });
    }

    [Test]
    public void Handle_GivenLongerPathWithLastTileOccupied_ExpectedFailure()
    {
        var rover1 = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var rover2 = new TestRover(new RoverId("r2"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile00 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var tile01 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 1).Value, Terrain.Flat);
        var tile02 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 2).Value, Terrain.Flat);
        tile02.AddRover(rover2.Id);

        var action = new MoveRoverAction(rover1.Id, PathLength.Create(2).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover1);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile00);
        _engine.Tiles.Add(tile01);
        _engine.Tiles.Add(tile02);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileFullFailure>());
        });
    }

    [Test]
    public void Handle_GivenValidMoveOfLength2_RoverTraversesAllExpectedTiles()
    {
        var rover = new TestRover(new RoverId("r1"), Direction.North(), [Capability.MoveForward], [Terrain.Flat]);
        var tile00 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 0).Value, Terrain.Flat);
        var tile01 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 1).Value, Terrain.Flat);
        var tile02 = new TestTile(new TileId(Guid.NewGuid()), Position.Create(0, 2).Value, Terrain.Flat);

        var action = new MoveRoverAction(rover.Id, PathLength.Create(2).Value, Direction.North());
        _engine.GetRoverResult = Maybe<IRover>.From(rover);
        _engine.GetTileOccupiedByResult = Maybe<ITile>.From(tile00);
        _engine.Tiles.Add(tile01);
        _engine.Tiles.Add(tile02);

        var result = _sut.Handle(action, _engine);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(_engine.TileChanges, Has.Count.EqualTo(2));
            Assert.That(_engine.TileChanges[0].From, Is.EqualTo(tile00.Id));
            Assert.That(_engine.TileChanges[0].To, Is.EqualTo(tile01.Id));
            Assert.That(_engine.TileChanges[1].From, Is.EqualTo(tile01.Id));
            Assert.That(_engine.TileChanges[1].To, Is.EqualTo(tile02.Id));
        });
    }
}
