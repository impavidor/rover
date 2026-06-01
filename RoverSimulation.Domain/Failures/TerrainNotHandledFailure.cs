using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Domain.Failures;

public class TerrainNotHandledFailure(Terrain terrain) : Failure($"Rover cannot traverse '{terrain}' terrain.");
