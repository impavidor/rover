using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.DomainEvents;
using RoverSimulation.Domain.Failures;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.Tests.Simulations;

[TestFixture]
public class SimulationTests
{
    private Simulation _simulation = null!;

    [SetUp]
    public void SetUp()
    {
        _simulation = new Simulation(new SimulationId(Guid.NewGuid()), new SimulationSettings(maxDeployedRovers: 3), []);
    }

    [Test]
    public void IsMapSet_WhenSimulationIsCreated_ShouldBeFalse()
    {
        Assert.That(_simulation.IsMapSet, Is.False);
    }

    [Test]
    public void CreateMap_WhenMapIsNotSet_ShouldSetTheMap()
    {
        var map = new MapBuilder().Build();

        _simulation.CreateMap(map);

        Assert.That(_simulation.IsMapSet, Is.True);
    }

    [Test]
    public void CreateMap_WhenMapIsNotSet_ShouldRaiseSimulationMapCreatedEvent()
    {
        _simulation.CreateMap(new MapBuilder().Build());

        Assert.That(_simulation.DomainEvents, Has.One.InstanceOf<SimulationMapCreatedEvent>());
    }

    [Test]
    public void CreateMap_WhenMapIsAlreadySet_ShouldReturnMapAlreadyPresentFailure()
    {
        _simulation.CreateMap(new MapBuilder().Build());

        var result = _simulation.CreateMap(new MapBuilder().Build());

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<MapAlreadyPresentFailure>());
        });
    }



    [Test]
    public void DeployBasicRover_WhenMapIsNotSet_ShouldReturnMapNotSetFailure()
    {
        var result = _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<MapNotSetFailure>());
        });
    }

    [Test]
    public void DeployBasicRover_WhenMaxDeployedRoversIsReached_ShouldReturnMaxDeployedRoversReachedFailure()
    {
        var simulation = new Simulation(new SimulationId(Guid.NewGuid()), new SimulationSettings(maxDeployedRovers: 2), []);
        simulation.CreateMap(CreateMapWithTiles(2));
        
        simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);
        simulation.DeployBasicRover(new RoverId("rover-2"), Direction.North(), Position.Create(1, 0).Value);

        var result = simulation.DeployBasicRover(new RoverId("rover-3"), Direction.North(), Position.Create(0, 0).Value);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<MaxDeployedRoversReachedFailure>());
        });
    }


    [Test]
    public void DeployBasicRover_WhenTileIsOccupied_ShouldReturnTileFullFailure()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        var result = _simulation.DeployBasicRover(new RoverId("rover-2"), Direction.North(), Position.Create(0, 0).Value);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileFullFailure>());
        });
    }

    [Test]
    public void DeployBasicRover_WhenTileDoesNotExist_ShouldReturnDeployFailedFailure()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));

        var result = _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(9, 9).Value);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<DeployFailedFailure>());
        });
    }

    [Test]
    public void DeployBasicRover_WhenTileIsEmpty_ShouldDeployRover()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));

        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        Assert.That(_simulation.IsDeployd(new RoverId("rover-1")), Is.True);
    }

    [Test]
    public void DeployBasicRover_WhenTileIsEmpty_ShouldRaiseRoverDeployedEvent()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));

        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        Assert.That(_simulation.DomainEvents, Has.One.InstanceOf<RoverDeployedEvent>());
    }

    [Test]
    public void IsDeployd_WhenRoverIsDeployed_ShouldReturnTrue()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        Assert.That(_simulation.IsDeployd(new RoverId("rover-1")), Is.True);
    }

    [Test]
    public void IsDeployd_WhenDifferentRoverIdIsProvided_ShouldReturnFalse()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        Assert.That(_simulation.IsDeployd(new RoverId("rover-2")), Is.False);
    }

    [Test]
    public void GetTileAt_WhenMapIsNotSet_ShouldReturnNone()
    {
        var result = _simulation.GetTileAt(Position.Create(0, 0).Value);

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetTileAt_WhenTileDoesNotExist_ShouldReturnNone()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));

        var result = _simulation.GetTileAt(Position.Create(9, 9).Value);

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetTileAt_WhenTileExists_ShouldReturnTileAtCorrectPosition()
    {
        var position = Position.Create(0, 0).Value;
        _simulation.CreateMap(CreateMapWithTiles(1));

        var result = _simulation.GetTileAt(position);

        Assert.Multiple(() =>
        {
            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value.Position, Is.EqualTo(position));
        });
    }

    [Test]
    public void GetRoverOrientation_WhenRoverIsNotDeployed_ShouldReturnNone()
    {
        var result = _simulation.GetRoverOrientation(new RoverId("rover-1"));

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetRoverOrientation_WhenRoverIsDeployed_ShouldReturnDeployedOrientation()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);

        var result = _simulation.GetRoverOrientation(new RoverId("rover-1"));

        Assert.Multiple(() =>
        {
            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value, Is.EqualTo(Direction.North()));
        });
    }

    [Test]
    public void GetRoverPosition_WhenRoverIsNotDeployed_ShouldReturnNone()
    {
        var result = _simulation.GetRoverPosition(new RoverId("rover-1"));

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetRoverPosition_WhenRoverIsDeployed_ShouldReturnInitialPosition()
    {
        var position = Position.Create(0, 0).Value;
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), position);

        var result = _simulation.GetRoverPosition(new RoverId("rover-1"));

        Assert.Multiple(() =>
        {
            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value, Is.EqualTo(position));
        });
    }

    [Test]
    public void GetTileOccupiedBy_WhenMapIsNotSet_ShouldReturnNone()
    {
        var result = _simulation.GetTileOccupiedBy(new RoverId("rover-1"));

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetTileOccupiedBy_WhenRoverIsNotDeployed_ShouldReturnNone()
    {
        _simulation.CreateMap(CreateMapWithTiles(1));

        var result = _simulation.GetTileOccupiedBy(new RoverId("rover-1"));

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetTileOccupiedBy_WhenRoverIsDeployed_ShouldReturnTileAtDeployPosition()
    {
        var position = Position.Create(0, 0).Value;
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), position);

        var result = _simulation.GetTileOccupiedBy(new RoverId("rover-1"));

        Assert.Multiple(() =>
        {
            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value.Position, Is.EqualTo(position));
        });
    }

    [Test]
    public void GetRover_WhenRoverIsNotDeployed_ShouldReturnNone()
    {
        var result = _simulation.GetRover(new RoverId("rover-1"));

        Assert.That(result.HasValue, Is.False);
    }

    [Test]
    public void GetRover_WhenRoverIsDeployed_ShouldReturnRoverWithMatchingId()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);

        var result = _simulation.GetRover(roverId);

        Assert.Multiple(() =>
        {
            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value.Id, Is.EqualTo(roverId));
        });
    }

    [Test]
    public void ChangeRoverOrientation_WhenRoverIsNotDeployed_ShouldReturnRoverNotDeployedFailure()
    {
        var result = _simulation.ChangeRoverOrientation(new RoverId("rover-1"), Direction.North());

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<RoverNotDeployedFailure>());
        });
    }

    [Test]
    public void ChangeRoverOrientation_WhenRoverIsDeployed_ShouldUpdateOrientation()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);

        _simulation.ChangeRoverOrientation(roverId, Direction.East());

        Assert.That(_simulation.GetRoverOrientation(roverId).Value, Is.EqualTo(Direction.East()));
    }

    [Test]
    public void ChangeRoverOrientation_WhenRoverIsDeployed_ShouldRaiseRoverOrientationChangedEvent()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);
        
        _simulation.ChangeRoverOrientation(roverId, Direction.East());

        Assert.That(_simulation.DomainEvents, Has.Some.InstanceOf<RoverOrientationChangedEvent>());
    }

    [Test]
    public void ChangeRoverTile_WhenMapIsNotSet_ShouldReturnMapNotSetFailure()
    {
        var result = _simulation.ChangeRoverTile(
            new RoverId("rover-1"),
            new TileId(Guid.NewGuid()),
            new TileId(Guid.NewGuid()));

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<MapNotSetFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenRoverIsNotDeployed_ShouldReturnRoverNotDeployedFailure()
    {
        _simulation.CreateMap(CreateMapWithTiles(2));
        var from = _simulation.GetTileAt(Position.Create(0, 0).Value).Value.Id;
        var to = _simulation.GetTileAt(Position.Create(1, 0).Value).Value.Id;

        var result = _simulation.ChangeRoverTile(new RoverId("rover-1"), from, to);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<RoverNotDeployedFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenFromTileDoesNotExist_ShouldReturnTileNotExitsFailure()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);

        var result = _simulation.ChangeRoverTile(
            roverId,
            new TileId(Guid.NewGuid()),
            new TileId(Guid.NewGuid()));

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileNotExitsFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenToTileDoesNotExist_ShouldReturnTileNotExitsFailure()
    {
        var roverId = new RoverId("rover-1");
        var deployPosition = Position.Create(0, 0).Value;
        _simulation.CreateMap(CreateMapWithTiles(1));
        _simulation.DeployBasicRover(roverId, Direction.North(), deployPosition);
        var from = _simulation.GetTileAt(deployPosition).Value.Id;

        var result = _simulation.ChangeRoverTile(
            roverId,
            from,
            new TileId(Guid.NewGuid()));

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileNotExitsFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenRoverIsNotOnFromTile_ShouldReturnRoverNotOnTileFailure()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(2));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);
        var from = _simulation.GetTileAt(Position.Create(1, 0).Value).Value.Id;
        var to = _simulation.GetTileAt(Position.Create(0, 0).Value).Value.Id;

        var result = _simulation.ChangeRoverTile(roverId, from, to);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<RoverNotOnTileFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenToTileIsFull_ShouldReturnTileFullFailure()
    {
        _simulation.CreateMap(CreateMapWithTiles(2));
        _simulation.DeployBasicRover(new RoverId("rover-1"), Direction.North(), Position.Create(0, 0).Value);
        _simulation.DeployBasicRover(new RoverId("rover-2"), Direction.North(), Position.Create(1, 0).Value);
        var from = _simulation.GetTileAt(Position.Create(0, 0).Value).Value.Id;
        var to = _simulation.GetTileAt(Position.Create(1, 0).Value).Value.Id;

        var result = _simulation.ChangeRoverTile(new RoverId("rover-1"), from, to);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Is.InstanceOf<TileFullFailure>());
        });
    }

    [Test]
    public void ChangeRoverTile_WhenValid_ShouldUpdateRoverPosition()
    {
        var roverId = new RoverId("rover-1");
        var destination = Position.Create(1, 0).Value;
        _simulation.CreateMap(CreateMapWithTiles(2));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);
        var from = _simulation.GetTileAt(Position.Create(0, 0).Value).Value.Id;
        var to = _simulation.GetTileAt(destination).Value.Id;

        _simulation.ChangeRoverTile(roverId, from, to);

        Assert.That(_simulation.GetRoverPosition(roverId).Value, Is.EqualTo(destination));
    }

    [Test]
    public void ChangeRoverTile_WhenValid_ShouldRaiseRoverPositionChangedEvent()
    {
        var roverId = new RoverId("rover-1");
        _simulation.CreateMap(CreateMapWithTiles(2));
        _simulation.DeployBasicRover(roverId, Direction.North(), Position.Create(0, 0).Value);
        var from = _simulation.GetTileAt(Position.Create(0, 0).Value).Value.Id;
        var to = _simulation.GetTileAt(Position.Create(1, 0).Value).Value.Id;

        _simulation.ChangeRoverTile(roverId, from, to);

        Assert.That(_simulation.DomainEvents, Has.Some.InstanceOf<RoverPositionChangedEvent>());
    }

    [Test]
    public void ApplyRoverAction_WhenNoHandlerAcceptsTheAction_ShouldThrowInvalidOperationException()
    {
        var simulation = new Simulation(
            new SimulationId(Guid.NewGuid()),
            new SimulationSettings(maxDeployedRovers: 3),
            [new DummyRoverActionHandler()]);

        Assert.That(
            () => simulation.ApplyRoverAction(new DummyRoverAction()),
            Throws.InstanceOf<InvalidOperationException>());
    }

    [Test]
    public void ApplyRoverAction_WhenHandlerAcceptsAndReturnsSuccess_ShouldReturnSuccess()
    {
        var simulation = new Simulation(
            new SimulationId(Guid.NewGuid()),
            new SimulationSettings(maxDeployedRovers: 3),
            [new DummyAcceptingRoverActionHandler(Result.Success<Empty, Failure>(Empty.Value))]);

        var result = simulation.ApplyRoverAction(new DummyRoverAction());

        Assert.That(result.IsSuccess, Is.True);
    }

    [Test]
    public void ApplyRoverAction_WhenHandlerAcceptsAndReturnsFailure_ShouldReturnFailure()
    {
        var simulation = new Simulation(
            new SimulationId(Guid.NewGuid()),
            new SimulationSettings(maxDeployedRovers: 3),
            [new DummyAcceptingRoverActionHandler(Result.Failure<Empty, Failure>(new MapNotSetFailure()))]);

        var result = simulation.ApplyRoverAction(new DummyRoverAction());

        Assert.That(result.IsFailure, Is.True);
    }

    private static Map CreateMapWithTiles(int count) => Enumerable.Range(0, count)
        .Aggregate(new MapBuilder(), (b, i) => b.AddBasicTile(Position.Create(i, 0).Value).Value)
        .Build();

    private class DummyRoverAction : IRoverAction { }

    private class DummyRoverActionHandler : IRoverActionHandler
    {
        public bool Accepts(IRoverAction action) => false;

        public Result<Empty, Failure> Handle(IRoverAction action, ISimulationEngine simulation) =>
            throw new NotImplementedException();
    }

    private class DummyAcceptingRoverActionHandler(Result<Empty, Failure> result) : IRoverActionHandler
    {
        public bool Accepts(IRoverAction action) => action is DummyRoverAction;

        public Result<Empty, Failure> Handle(IRoverAction action, ISimulationEngine simulation) => result;
    }
}
