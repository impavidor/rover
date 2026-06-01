using CSharpFunctionalExtensions;
using RoverSimulation.Common;
using RoverSimulation.Domain.Maps;

namespace RoverSimulation.Application.CreateMap;

public interface ICreateSimpleMapFactory
{
    Result<Map, Failure> Create(int width, int height);
}
