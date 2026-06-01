using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Rovers;

public interface IRover
{
    RoverId Id { get; }
    Direction Orientation { get; }
    bool CanDo(Capability capability);
    bool CanNavigate(Terrain terrain);
    Capability RequiredCapabilityFor(Direction direction);
}
