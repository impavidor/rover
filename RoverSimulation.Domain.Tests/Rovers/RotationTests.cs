using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Rovers;

[TestFixture]
public class RotationTests
{
    [TestCase(-1)]
    [TestCase(361)]
    public void Create_ShouldFail_WhenAngleIsOutOfRange(int angle)
    {
        var result = Rotation.Create(angle);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void Create_ShouldSucceed_WhenAngleIs180()
    {
        var result = Rotation.Create(180);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Degrees, Is.EqualTo(180));
    }
}
