using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Tests.Rovers;

[TestFixture]
public class DirectionTests
{
    [TestCase(-1)]
    [TestCase(361)]
    public void Create_ShouldFail_WhenDegreesIsOutOfRange(int degrees)
    {
        var result = Direction.Create(degrees);

        Assert.That(result.IsFailure, Is.True);
    }

    [Test]
    public void Create_ShouldSucceed_WhenDegreesIsValid()
    {
        var result = Direction.Create(80);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Degrees, Is.EqualTo(80));
    }

    [Test]
    public void North_ShouldHave_ZeroDegrees() =>
        Assert.That(Direction.North().Degrees, Is.EqualTo(0));

    [Test]
    public void East_ShouldHave_NinetyDegrees() =>
        Assert.That(Direction.East().Degrees, Is.EqualTo(90));

    [Test]
    public void South_ShouldHave_OneHundredEightyDegrees() =>
        Assert.That(Direction.South().Degrees, Is.EqualTo(180));

    [Test]
    public void West_ShouldHave_TwoHundredSeventyDegrees() =>
        Assert.That(Direction.West().Degrees, Is.EqualTo(270));

    [TestCase(0,   90,  90)]
    [TestCase(90,  90,  180)]
    [TestCase(180, 90,  270)]
    public void Rotate_Right_ShouldReturnCorrectDegrees_WhenNoWrap(int start, int rotation, int expected)
    {
        var result = Direction.Create(start).Value.Rotate(Rotation.Create(rotation).Value, RotationDirection.Right);

        Assert.That(result.Degrees, Is.EqualTo(expected));
    }

    [Test]
    public void Rotate_Right_ShouldWrapToZero_WhenPassingThreeSixty()
    {
        var result = Direction.West().Rotate(Rotation.Quarter, RotationDirection.Right);

        Assert.That(result.Degrees, Is.EqualTo(0));
    }

    [TestCase(90,  90,  0)]
    [TestCase(180, 90,  90)]
    [TestCase(270, 90,  180)]
    public void Rotate_Left_ShouldReturnCorrectDegrees_WhenNoWrap(int start, int rotation, int expected)
    {
        var result = Direction.Create(start).Value.Rotate(Rotation.Create(rotation).Value, RotationDirection.Left);

        Assert.That(result.Degrees, Is.EqualTo(expected));
    }

    [Test]
    public void Rotate_Left_ShouldWrapToTwoSevenenty_WhenPassingZero()
    {
        var result = Direction.North().Rotate(Rotation.Quarter, RotationDirection.Left);

        Assert.That(result.Degrees, Is.EqualTo(270));
    }
}
