using TextAdventure.Models;

namespace TextAdventure.Models
{
    public class Player
    {
        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public Inventory Inventory { get; }
        public Room CurrentRoom { get; private set; }
        public bool IsAlive => Health > 0;

        private const int SwordDamage = 30;
        private const int FistDamage = 10;

        public Player(string name, int health, Room startRoom)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            Inventory = new Inventory();
            CurrentRoom = startRoom;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0) throw new ArgumentException("Damage mag niet negatief zijn.", nameof(damage));
            Health = Math.Max(0, Health - damage);
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentException("Heal amount mag niet negatief zijn.", nameof(amount));
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public int GetAttackDamage()
        {
            return Inventory.HasItem("zwaard") ? SwordDamage : FistDamage;
        }

        public bool MoveTo(string direction)
        {
            var nextRoom = CurrentRoom.GetExit(direction);
            if (nextRoom == null) return false;
            CurrentRoom = nextRoom;
            return true;
        }

        public bool PickUpItem(string itemName)
        {
            var item = CurrentRoom.PickUpItem(itemName);
            if (item == null) return false;
            Inventory.AddItem(item);
            return true;
        }

        public override string ToString() =>
            $"{Name} (HP: {Health}/{MaxHealth})";
    }
}
