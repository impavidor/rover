using RoverSimulation.Domain.RoverActions;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Application.MoveRover;

public interface INotationActionResolver
{
    IRoverAction Resolve(MovementType movementType, RoverId roverId);
}
