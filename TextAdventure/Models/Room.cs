using System.Collections.Generic;
using System.Linq;

namespace TextAdventure.Models
{
    public class Room
    {
        public string Name { get; }
        public string Description { get; }
        public Monster? Monster { get; private set; }

        private readonly List<Item> _items = new();
        private readonly Dictionary<string, Room> _exits = new();

        public IReadOnlyList<Item> Items => _items.AsReadOnly();
        public IReadOnlyDictionary<string, Room> Exits => _exits;

        public Room(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public void AddItem(Item item) => _items.Add(item);

        public Item? PickUpItem(string itemName)
        {
            var item = _items.FirstOrDefault(i =>
                i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
            if (item != null) _items.Remove(item);
            return item;
        }

        public void SetExit(string direction, Room room)
        {
            _exits[direction.ToLower()] = room;
        }

        public Room? GetExit(string direction)
        {
            _exits.TryGetValue(direction.ToLower(), out var room);
            return room;
        }

        public void SetMonster(Monster monster) => Monster = monster;

        public void ClearMonster() => Monster = null;

        public bool HasMonster => Monster != null && Monster.IsAlive;

        public string GetDescription()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"\n=== {Name} ===");
            sb.AppendLine(Description);

            if (_items.Count > 0)
            {
                sb.AppendLine("\nItems in deze kamer:");
                foreach (var item in _items)
                    sb.AppendLine($"  - {item.Name}");
            }

            if (HasMonster)
                sb.AppendLine($"\n⚠️  Er is een {Monster!.Name} aanwezig! ({Monster})");

            if (_exits.Count > 0)
            {
                sb.Append("\nUitgangen: ");
                sb.AppendLine(string.Join(", ", _exits.Keys));
            }

            return sb.ToString();
        }
    }
}
