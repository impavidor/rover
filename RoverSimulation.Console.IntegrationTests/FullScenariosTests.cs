using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using RoverSimulation.Console;

namespace RoverSimulation.Console.IntegrationTests;

[TestFixture]
public class FullScenariosTests
{
    private RoverConsoleController _controller = null!;

    [SetUp]
    public async Task SetUp()
    {
        var provider = new ServiceCollection()
            .AddRoverSimulation()
            .BuildServiceProvider();

        _controller = provider.GetRequiredService<RoverConsoleController>();

        await _controller.CreateSimpleMap("5", "5");
    }

    [Test]
    public async Task Scenario1_Rover1_2N_LMLMLMLMM_Ends1_3N()
    {
        await _controller.DeployRover("rover1", "1", "2", "N");

        var result = await _controller.MoveRoverNotation("rover1", "LMLMLMLMM");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("rover1"), Is.EqualTo("1 3 N"));
    }

    [Test]
    public async Task Scenario2_Rover3_3E_MMRMMRMRRM_Ends5_1E()
    {
        await _controller.DeployRover("rover1", "3", "3", "E");

        var result = await _controller.MoveRoverNotation("rover1", "MMRMMRMRRM");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
        Assert.That(await _controller.GetRoverInfo("rover1"), Is.EqualTo("5 1 E"));
    }
}
