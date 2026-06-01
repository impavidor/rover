using RoverSimulation.Common;

namespace RoverSimulation.Application.ApplicationFailures;

public class RoverNotFoundFailure(string roverId) : Failure($"Rover '{roverId}' not found.");
