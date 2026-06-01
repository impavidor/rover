using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Rovers;


internal abstract class Rover(RoverId id, Direction orientation, IEnumerable<Capability> capabilities, IEnumerable<Terrain> handledTerrains) : Entity<RoverId>(id), IRover

{
    public Direction Orientation { get; private set; } = orientation;
    public IReadOnlyList<Capability> Capabilities { get; } = [.. capabilities];
    public IReadOnlyList<Terrain> HandledTerrains { get; } = [.. handledTerrains];
    public bool CanDo(Capability capability)
    {
        return Capabilities.Contains(capability);
    }
    public bool CanNavigate(Terrain terrain)
    {
        return HandledTerrains.Contains(terrain);
    }

    public Capability RequiredCapabilityFor(Direction direction)
    {
        var relativeDegrees = (direction.Degrees - Orientation.Degrees + 360) % 360;
        return relativeDegrees switch
        {
            < 45 or >= 315 => Capability.MoveForward,
            >= 45 and < 135 => Capability.MoveSideRight,
            < 225 => Capability.MoveBackward,
            _ => Capability.MoveSideLeft
        };
    }

    internal void ChangeOrientation(Direction orientation) =>
        Orientation = orientation;
}
