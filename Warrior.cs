/// <summary>
/// Derived class yang mewarisi dari Character.
/// Menunjukkan Inheritance dan Overriding.
/// </summary>
// --- 4. Inheritance ---
public class Warrior : Character
{
    public int Rage { get; private set; }

    public Warrior(string name, int level, int health, Weapon weapon, int startingRage)
        : base(name, level, health, weapon) // Memanggil constructor base class
    {
        Rage = startingRage;
    }

    // --- 5.1. Polymorphism (Overriding) ---
    // Meng-override method dari base class, sesuaikan dengan parameter baru
    public override void UseSpecialAbility(Character target)
    {
        if (Rage >= 10)
        {
            int specialDamage = EquippedWeapon.Damage + (Level * 2); // Damage = Damage Senjata + bonus dari Level
            Console.WriteLine($"⚔️ {Name} menggunakan 'Power Strike' pada {target.Name} dan memberikan {specialDamage} damage!");
            
            // Terapkan damage ke target
            target.TakeDamage(specialDamage);

            Rage -= 10;
        }
        else
        {
            Console.WriteLine($"{Name} tidak punya cukup Rage untuk 'Power Strike'.");
        }
    }
}