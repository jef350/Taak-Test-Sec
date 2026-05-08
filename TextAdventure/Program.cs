using TextAdventure.Engine;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║    MINI TEXT ADVENTURE - KASTEEL     ║");
Console.WriteLine("╚══════════════════════════════════════╝");
Console.WriteLine();
Console.Write("Wat is je naam, held? ");
var name = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(name))
    name = "Anoniem";

var game = new GameEngine(name);

Console.WriteLine($"\nWelkom, {name}! Je avontuur begint...");
Console.WriteLine("Typ 'help' voor een overzicht van commando's.\n");
Console.WriteLine(game.Player.CurrentRoom.GetDescription());

while (game.IsRunning)
{
    Console.Write("\n> ");
    var input = Console.ReadLine() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(input))
        continue;

    var result = game.ProcessCommand(input);
    Console.WriteLine(result);
}

Console.WriteLine("\nDruk op Enter om af te sluiten...");
Console.ReadLine();
