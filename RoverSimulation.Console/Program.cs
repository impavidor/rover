using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RoverSimulation.Console;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .Build();

var services = new ServiceCollection()
    .AddRoverSimulation(config)
    .BuildServiceProvider();

var controller = services.GetRequiredService<RoverConsoleController>();

Console.WriteLine("Welcome to Rover Simulation");
Console.WriteLine("Available commands: " +
    "createSimpleMap x y | " +
    "deployRover id x y orientation | " +
    "moveRoverNotation id movementType | " +
    "getRoverInfo id");

while (true)
{
    Console.Write("\n> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    var parts = input.Split(' ');

    switch (parts[0].ToLower())
    {
        case "createsimplemap":
            Console.WriteLine(await controller.CreateSimpleMap(TryGetPartAt(1, parts), TryGetPartAt(2, parts)));
            break;

        case "deployrover":
            Console.WriteLine(await controller.DeployRover(TryGetPartAt(1, parts), TryGetPartAt(2, parts), TryGetPartAt(3, parts), TryGetPartAt(4, parts)));
            break;

        case "moverovernotation":
            Console.WriteLine(await controller.MoveRoverNotation(TryGetPartAt(1, parts), TryGetPartAt(2, parts)));
            break;

        case "getroverinfo":
            Console.WriteLine(await controller.GetRoverInfo(TryGetPartAt(1, parts)));
            break;

        default:
            Console.WriteLine("Unknown command");
            break;
    }
}

static string? TryGetPartAt(int partIndex, string[]? parts)
{
    if (parts == null || partIndex >= parts.Length)
        return null;
    return parts[partIndex];
}
