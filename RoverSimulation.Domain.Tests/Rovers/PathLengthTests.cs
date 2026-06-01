using RoverSimulation.Domain.Simulations;

namespace RoverSimulation.Domain.Tests.Rovers;

[TestFixture]
public class PathLengthTests
{
    [TestCase(0)]
    [TestCase(-1)]
    public void Create_ShouldFail_WhenTIsNotGreaterThanZero(int tiles)
    {
        var result = PathLength.Create(tiles);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void Create_ShouldSucceed_WhenPositiveNumber()
    {
        var result = PathLength.Create(5);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Value, Is.EqualTo(5));
    }
}
