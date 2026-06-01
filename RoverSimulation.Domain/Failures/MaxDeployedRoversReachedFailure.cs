using RoverSimulation.Common;

namespace RoverSimulation.Domain.Failures;

public class MaxDeployedRoversReachedFailure(int max) : Failure($"Cannot deploy rover: maximum of {max} deployed rovers reached.");
