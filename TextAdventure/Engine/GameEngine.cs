using TextAdventure.Models;

namespace TextAdventure.Engine
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    public class GameEngine
    {
        public Player Player { get; private set; }
        public GameState State { get; private set; }
        public bool IsRunning => State == GameState.Playing;

        public GameEngine(string playerName)
        {
            var world = new GameWorld();
            Player = new Player(playerName, 100, world.StartRoom);
            State = GameState.Playing;
        }

        public GameEngine(string playerName, Room startRoom)
        {
            Player = new Player(playerName, 100, startRoom);
            State = GameState.Playing;
        }

        public string ProcessCommand(string input)
        {
            if (State != GameState.Playing)
                return State == GameState.Won
                    ? "Het spel is voorbij. Je hebt gewonnen! 🏆"
                    : "Het spel is voorbij. Je bent gestorven. 💀";

            var parts = input.Trim().ToLower().Split(' ', 2);
            var command = parts[0];
            var argument = parts.Length > 1 ? parts[1] : string.Empty;

            return command switch
            {
                "ga" or "loop" or "beweeg" => HandleMove(argument),
                "pak" or "neem" or "oppakken" => HandlePickUp(argument),
                "inventaris" or "inv" or "i" => Player.Inventory.ToString(),
                "kijk" or "k" => Player.CurrentRoom.GetDescription(),
                "aanval" or "vecht" or "a" => HandleAttack(),
                "drink" => HandleDrink(argument),
                "status" or "hp" => GetPlayerStatus(),
                "help" or "?" => GetHelpText(),
                "stop" or "quit" or "exit" => HandleQuit(),
                _ => $"Ik begrijp '{input}' niet. Typ 'help' voor een lijst van commando's."
            };
        }

        private string HandleMove(string direction)
        {
            if (string.IsNullOrWhiteSpace(direction))
                return "Waarheen wil je gaan? (noord, zuid, oost, west)";

            if (Player.CurrentRoom.HasMonster)
                return $"Je kan niet vluchten! De {Player.CurrentRoom.Monster!.Name} blokkeert de uitgang!";

            bool moved = Player.MoveTo(direction);
            if (!moved)
                return $"Je kan niet naar het {direction} gaan.";

            return Player.CurrentRoom.GetDescription();
        }

        private string HandlePickUp(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                return "Wat wil je oppakken?";

            bool picked = Player.PickUpItem(itemName);
            if (!picked)
                return $"Er is geen '{itemName}' in deze kamer.";

            return $"Je pakt de {itemName} op.";
        }

        private string HandleAttack()
        {
            var room = Player.CurrentRoom;
            if (!room.HasMonster)
                return "Er is hier niets om aan te vallen.";

            var monster = room.Monster!;
            var result = new System.Text.StringBuilder();

            int playerDamage = Player.GetAttackDamage();
            monster.TakeDamage(playerDamage);
            result.AppendLine($"Je valt de {monster.Name} aan voor {playerDamage} schade! ({monster})");

            if (!monster.IsAlive)
            {
                room.ClearMonster();
                result.AppendLine($"Je verslaat de {monster.Name}! 🎉");

                CheckWinCondition(result);
                return result.ToString();
            }

            int monsterDamage = monster.Attack();
            Player.TakeDamage(monsterDamage);
            result.AppendLine($"De {monster.Name} slaat terug voor {monsterDamage} schade! ({Player})");

            if (!Player.IsAlive)
            {
                State = GameState.Lost;
                result.AppendLine("\n💀 Je bent gestorven. Game over!");
            }

            return result.ToString();
        }

        private string HandleDrink(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                itemName = "magie-drankje";

            if (!Player.Inventory.HasItem(itemName))
                return $"Je hebt geen '{itemName}' in je inventaris.";

            if (itemName == "magie-drankje")
            {
                Player.Inventory.RemoveItem(itemName);
                Player.Heal(40);
                return $"Je drinkt het magische drankje en herstelt 40 HP! ({Player})";
            }

            return $"Je kan de {itemName} niet drinken.";
        }

        private string GetPlayerStatus()
        {
            return $"{Player}\nKamer: {Player.CurrentRoom.Name}\n{Player.Inventory}";
        }

        private string GetHelpText()
        {
            return """
                === BESCHIKBARE COMMANDO'S ===
                ga [richting]       - Beweeg naar noord, zuid, oost of west
                pak [item]          - Pak een item op uit de kamer
                inventaris (inv)    - Bekijk je inventaris
                kijk (k)            - Bekijk de huidige kamer
                aanval (a)          - Val het monster in de kamer aan
                drink [item]        - Drink een item (bv. magie-drankje)
                status (hp)         - Bekijk je status
                stop                - Stop het spel
                ==============================
                """;
        }

        private string HandleQuit()
        {
            State = GameState.Lost;
            return "Je verlaat het kasteel als een lafaard. Tot de volgende keer!";
        }

        private void CheckWinCondition(System.Text.StringBuilder result)
        {
            if (Player.CurrentRoom.Name == "Troonzaal")
            {
                State = GameState.Won;
                result.AppendLine("\n🏆 GEFELICITEERD! Je hebt de Draak verslagen en het kasteel bevrijd!");
                result.AppendLine("Je bent de held van het koninkrijk!");
            }
        }
    }
}
