namespace TextAdventure.Models
{
    public class Monster
    {
        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public int AttackDamage { get; }
        public bool IsAlive => Health > 0;

        public Monster(string name, int health, int attackDamage)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            AttackDamage = attackDamage;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0) throw new ArgumentException("Damage mag niet negatief zijn.", nameof(damage));
            Health = Math.Max(0, Health - damage);
        }

        public int Attack() => AttackDamage;

        public override string ToString() =>
            $"{Name} (HP: {Health}/{MaxHealth})";
    }
}
