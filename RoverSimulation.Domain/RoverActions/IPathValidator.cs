using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;
using RoverSimulation.Domain.Rovers;

namespace RoverSimulation.Domain.RoverActions;

internal interface IPathValidator
{
    Result<Empty, Failure> CanNavigateTile(IRover rover, ITile current);
}
