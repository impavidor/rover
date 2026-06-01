using RoverSimulation.Common;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Failures;

public class RoverCantDoActionFailure(RoverId roverId, Capability capability) : Failure($"Rover '{roverId.Value}' does not have the capability to perform '{capability}'.");
