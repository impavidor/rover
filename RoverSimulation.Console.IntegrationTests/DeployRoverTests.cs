using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using RoverSimulation.Console;

namespace RoverSimulation.Console.IntegrationTests;

[TestFixture]
public class DeployRoverTests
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
    public async Task DeployRover_RoverIsAtExpectedPosition()
    {
        var result =  await _controller.DeployRover("rover1", "2", "3", "N");
        Assert.That(result, Is.EqualTo("Command Executed Successfully"));

        var info = await _controller.GetRoverInfo("rover1");

        Assert.That(info, Is.EqualTo("2 3 N"));
    }

    [Test]
    public async Task DeployRover_WithoutMap_ReturnsError()
    {
        var provider = new ServiceCollection()
            .AddRoverSimulation()
            .BuildServiceProvider();

        var controllerWithoutMap = provider.GetRequiredService<RoverConsoleController>();

        var result = await controllerWithoutMap.DeployRover("rover1", "2", "3", "N");

        Assert.That(result, Is.EqualTo("No map has been set for this simulation."));
    }

    [TestCase("rover1", null, "3", "N", "x is required")]
    [TestCase("rover1", "2", null, "N", "y is required")]
    public async Task DeployRover_MissingParameters_ReturnsError(string? id, string? x, string? y, string? orientation, string expectedError)
    {
        var result = await _controller.DeployRover(id, x, y, orientation);

        Assert.That(result, Is.EqualTo(expectedError));
    }

    [TestCase("rover1", "abc", "3", "N", "x is invalid: must be a valid integer")]
    [TestCase("rover1", "2", "xyz", "N", "y is invalid: must be a valid integer")]
    public async Task DeployRover_InvalidParameters_ReturnsError(string? id, string? x, string? y, string? orientation, string expectedError)
    {
        var result = await _controller.DeployRover(id, x, y, orientation);

        Assert.That(result, Is.EqualTo(expectedError));
    }

    [Test]
    public async Task DeployRover_MultipleRovers_EachAtExpectedPosition()
    {
        await _controller.DeployRover("rover1", "1", "1", "N");
        await _controller.DeployRover("rover2", "5", "5", "E");
        await _controller.DeployRover("rover3", "9", "9", "S");

        Assert.That(await _controller.GetRoverInfo("rover1"), Is.EqualTo("1 1 N"));
        Assert.That(await _controller.GetRoverInfo("rover2"), Is.EqualTo("5 5 E"));
        Assert.That(await _controller.GetRoverInfo("rover3"), Is.EqualTo("9 9 S"));
    }

    [Test]
    public async Task DeployRover_OccupiedPosition_ReturnsError()
    {
        await _controller.DeployRover("rover1", "2", "3", "N");

        var result = await _controller.DeployRover("rover2", "2", "3", "N");

        Assert.That(result, Is.EqualTo("Tile '2, 3' has no available spots."));
    }

    [TestCase("rover1", "11", "5", "N")]
    [TestCase("rover1", "5", "11", "N")]
    [TestCase("rover1", "99", "99", "N")]
    public async Task DeployRover_OutsideMapBoundaries_ReturnsError(string id, string x, string y, string orientation)
    {
        var result = await _controller.DeployRover(id, x, y, orientation);

        Assert.That(result, Is.EqualTo("Rover deployment failed: position is outside the map boundaries."));
    }
}
