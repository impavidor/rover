using RoverSimulation.Common.Domain;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.RoverActions;

public record RotateRoverAction(RoverId RoverId, Rotation Rotation, RotationDirection RotationDirection) : ValueObject, IRoverAction;
