using RoverSimulation.Common;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.Failures;

public class RoverNotDeployedFailure(RoverId roverId) : Failure($"Rover '{roverId.Value}' is not deployed in this simulation.");
