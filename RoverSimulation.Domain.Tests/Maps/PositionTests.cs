using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Maps;

[TestFixture]
public class PositionTests
{
    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    public void Create_ShouldFail_WhenXOrYIsLessThanZero(int x, int y)
    {
        var result = Position.Create(x, y);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void Create_ShouldSucceed_WhenXAndYArePositive()
    {
        var result = Position.Create(3, 5);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value.X, Is.EqualTo(3));
            Assert.That(result.Value.Y, Is.EqualTo(5));
        });
    }

    // North: < 45 or >= 315 → (0, +1)
    [TestCase(0,   5, 6)]
    [TestCase(44,  5, 6)]
    [TestCase(360, 5, 6)]
    // East: >= 45 and < 135 → (+1, 0)
    [TestCase(45,  6, 5)]
    [TestCase(134, 6, 5)]
    // South: >= 135 and < 225 → (0, -1)
    [TestCase(135, 5, 4)]
    [TestCase(224, 5, 4)]
    // West: >= 225 and < 315 → (-1, 0)
    [TestCase(225, 4, 5)]
    [TestCase(314, 4, 5)]
    public void CreateNext_ShouldReturnCorrectPosition(int degrees, int expectedX, int expectedY)
    {
        var position = Position.Create(5, 5).Value;
        var direction = Direction.Create(degrees).Value;

        var result = position.CreateNext(direction);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value.X, Is.EqualTo(expectedX));
            Assert.That(result.Value.Y, Is.EqualTo(expectedY));
        });
    }
}
