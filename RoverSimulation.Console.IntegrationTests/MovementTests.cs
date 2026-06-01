using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using RoverSimulation.Console;

namespace RoverSimulation.Console.IntegrationTests;

[TestFixture]
public class MovementTests
{
    private RoverConsoleController _controller = null!;

    [SetUp]
    public async Task SetUp()
    {
        var provider = new ServiceCollection()
            .AddRoverSimulation()
            .BuildServiceProvider();

        _controller = provider.GetRequiredService<RoverConsoleController>();

        await _controller.CreateSimpleMap("10", "10");
    }

    [Test]
    public async Task RotateRight_FromNorth_RoverFacesEast()
    {
        await _controller.DeployRover("drone1", "5", "5", "N");

        var result = await _controller.MoveRoverNotation("drone1", "R");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("5 5 E"));
    }

    [Test]
    public async Task RotateLeft_FromNorth_RoverFacesWest()
    {
        await _controller.DeployRover("drone1", "5", "5", "N");

        var result = await _controller.MoveRoverNotation("drone1", "L");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("5 5 W"));
    }

    [Test]
    public async Task RotateLeftThreeTimes_FromNorth_RoverFacesEast()
    {
        await _controller.DeployRover("drone1", "5", "5", "N");

        var result = await _controller.MoveRoverNotation("drone1", "LLL");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("5 5 E"));
    }

    [Test]
    public async Task RotateLeftRightAlternating_FromNorth_RoverFacesNorth()
    {
        await _controller.DeployRover("drone1", "5", "5", "N");

        var result = await _controller.MoveRoverNotation("drone1", "LRLR");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("5 5 N"));
    }

    [Test]
    public async Task MoveForward_FromNorth_DroneMovesNorth()
    {
        await _controller.DeployRover("drone1", "1", "2", "N");

        var result = await _controller.MoveRoverNotation("drone1", "M");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("1 3 N"));
    }

    [Test]
    public async Task MoveForwardThreeTimes_FromEast_DroneMovesEast()
    {
        await _controller.DeployRover("drone1", "1", "2", "E");

        var result = await _controller.MoveRoverNotation("drone1", "MMM");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("4 2 E"));
    }

    [Test]
    public async Task MoveForwardThreeTimes_FromSouth_DroneMovesSouth()
    {
        await _controller.DeployRover("drone1", "5", "5", "S");

        var result = await _controller.MoveRoverNotation("drone1", "MMM");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("5 2 S"));
    }

    [Test]
    public async Task MoveForward_FromSouthAtOrigin_ReturnsOutOfBoundsError()
    {
        await _controller.DeployRover("drone1", "0", "0", "S");

        var result = await _controller.MoveRoverNotation("drone1", "M");

        Assert.That(result, Is.EqualTo("No tile adjacent to '0, 0' in the movement direction."));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("0 0 S"));
    }

    [Test]
    public async Task MoveForward_IntoOccupiedTile_ReturnsErrorAndDroneDoesNotMove()
    {
        await _controller.DeployRover("drone1", "1", "1", "N");
        await _controller.DeployRover("drone2", "1", "2", "N");

        var result = await _controller.MoveRoverNotation("drone1", "M");

        Assert.That(result, Is.EqualTo("Tile '1, 2' has no available spots."));
        Assert.That(await _controller.GetRoverInfo("drone1"), Is.EqualTo("1 1 N"));
    }

    [Test]
    public async Task InvalidMovementNotation_ReturnsError()
    {
        await _controller.DeployRover("drone1", "5", "5", "N");

        var result = await _controller.MoveRoverNotation("drone1", "X");

        Assert.That(result, Is.EqualTo("Movement list contains invalid characters. Only 'L', 'R', 'M' are allowed."));
    }
}
