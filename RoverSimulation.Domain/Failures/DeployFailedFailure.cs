using RoverSimulation.Common;

namespace RoverSimulation.Domain.Failures;

public class DeployFailedFailure(string reason) : Failure($"Rover deployment failed: {reason}");
