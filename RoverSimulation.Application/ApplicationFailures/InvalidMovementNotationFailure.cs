using RoverSimulation.Common;

namespace RoverSimulation.Application.ApplicationFailures;

public class InvalidMovementNotationFailure(char character)
    : Failure($"Invalid movement notation character '{character}'. Only 'L', 'R', 'M' are allowed.");
