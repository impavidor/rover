using RoverSimulation.Domain.Rovers;
using RoverSimulation.Domain.Simulations;
using RoverSimulation.Common.Domain;

namespace RoverSimulation.Domain.RoverActions;

public record MoveRoverAction(RoverId RoverId, PathLength PathLength, Direction Direction) :ValueObject, IRoverAction;
