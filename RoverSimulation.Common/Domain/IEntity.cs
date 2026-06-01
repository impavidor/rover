namespace RoverSimulation.Common.Domain;

public interface IEntity<TId>
{
    TId Id { get; }
}
