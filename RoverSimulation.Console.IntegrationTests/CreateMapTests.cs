using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using RoverSimulation.Console;

namespace RoverSimulation.Console.IntegrationTests;

[TestFixture]
public class CreateMapTests
{
    private RoverConsoleController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        var provider = new ServiceCollection()
            .AddRoverSimulation()
            .BuildServiceProvider();

        _controller = provider.GetRequiredService<RoverConsoleController>();
    }

    [Test]
    public async Task CreateSimpleMap_ValidInput_ReturnsSuccess()
    {
        var result = await _controller.CreateSimpleMap("10", "10");

        Assert.That(result, Is.EqualTo("Command Executed Successfully"));
    }

    [TestCase("abc", "10", "width is invalid: must be a valid integer")]
    [TestCase("10", "xyz", "height is invalid: must be a valid integer")]
    public async Task CreateSimpleMap_NonNumericCoordinates_ReturnsError(string width, string height, string expectedError)
    {
        var result = await _controller.CreateSimpleMap(width, height);

        Assert.That(result, Is.EqualTo(expectedError));
    }

    [TestCase("-1", "10", "width is invalid: must be a positive integer")]
    [TestCase("10", "-1", "height is invalid: must be a positive integer")]
    public async Task CreateSimpleMap_NegativeCoordinates_ReturnsError(string width, string height, string expectedError)
    {
        var result = await _controller.CreateSimpleMap(width, height);

        Assert.That(result, Is.EqualTo(expectedError));
    }
}
