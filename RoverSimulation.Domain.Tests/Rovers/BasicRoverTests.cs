using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Rovers;

[TestFixture]
public class BasicRoverTests
{
    [Test]
    public void BasicRover_ShouldInitialize_WithCorrectOrientation()
    {
        var orientation = Direction.North();
        var rover = new BasicRover(new RoverId("rover-1"), orientation);

        Assert.That(rover.Orientation, Is.EqualTo(orientation));
    }

    [Test]
    public void BasicRover_ShouldInitialize_WithCorrectCapabilities()
    {
        var rover = new BasicRover(new RoverId("rover-1"), Direction.North());

        Assert.That(rover.Capabilities, Is.EquivalentTo([
            Capability.TurnLeft,
            Capability.TurnRight,
            Capability.MoveForward
        ]));
    }

    [Test]
    public void BasicRover_ShouldInitialize_WithCorrectHandledTerrains()
    {
        var rover = new BasicRover(new RoverId("rover-1"), Direction.North());

        Assert.That(rover.HandledTerrains, Is.EquivalentTo([Terrain.Flat]));
    }

    [TestCase(Capability.MoveForward, true)]
    [TestCase(Capability.MoveBackward, false)]
    public void BasicRover_CanDo_ShouldReturnExpectedResult(Capability capability, bool expected)
    {
        var rover = new BasicRover(new RoverId("rover-1"), Direction.North());

        Assert.That(rover.CanDo(capability), Is.EqualTo(expected));
    }

    [TestCase(Terrain.Flat, true)]
    [TestCase(Terrain.Rock, false)]
    public void BasicRover_CanNavigate_ShouldReturnExpectedResult(Terrain terrain, bool expected)
    {
        var rover = new BasicRover(new RoverId("rover-1"), Direction.North());

        Assert.That(rover.CanNavigate(terrain), Is.EqualTo(expected));
    }

    private static IEnumerable<TestCaseData> RequiredCapabilityCases =>
    [
        new TestCaseData(Direction.North(), Direction.North(), Capability.MoveForward),
        new TestCaseData(Direction.North(), Direction.East(),  Capability.MoveSideRight),
        new TestCaseData(Direction.North(), Direction.South(), Capability.MoveBackward),
        new TestCaseData(Direction.North(), Direction.West(),  Capability.MoveSideLeft),
  
        new TestCaseData(Direction.South(), Direction.North(), Capability.MoveBackward),
        new TestCaseData(Direction.South(), Direction.East(),  Capability.MoveSideLeft),
        new TestCaseData(Direction.South(), Direction.South(), Capability.MoveForward),
        new TestCaseData(Direction.South(), Direction.West(),  Capability.MoveSideRight),
  
    ];

    [TestCaseSource(nameof(RequiredCapabilityCases))]
    public void BasicRover_RequiredCapabilityFor_ShouldReturnExpectedCapability(
        Direction orientation, Direction target, Capability expected)
    {
        var rover = new BasicRover(new RoverId("rover-1"), orientation);

        Assert.That(rover.RequiredCapabilityFor(target), Is.EqualTo(expected));
    }

    [Test]
    public void BasicRover_ChangeOrientation_ShouldUpdateOrientation()
    {
        var rover = new BasicRover(new RoverId("rover-1"), Direction.North());

        rover.ChangeOrientation(Direction.East());

        Assert.That(rover.Orientation, Is.EqualTo(Direction.East()));
    }
}
