using System.Collections.Generic;
using System.Linq;

namespace TextAdventure.Models
{
    public class Inventory
    {
        private readonly List<Item> _items = new();

        public IReadOnlyList<Item> Items => _items.AsReadOnly();

        public void AddItem(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public bool RemoveItem(string itemName)
        {
            var item = _items.FirstOrDefault(i =>
                i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
            if (item == null) return false;
            _items.Remove(item);
            return true;
        }

        public bool HasItem(string itemName) =>
            _items.Any(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));

        public Item? GetItem(string itemName) =>
            _items.FirstOrDefault(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));

        public int Count => _items.Count;

        public override string ToString()
        {
            if (_items.Count == 0) return "Je inventaris is leeg.";
            return "Inventaris:\n" + string.Join("\n", _items.Select(i => $"  - {i.Name}"));
        }
    }
}
