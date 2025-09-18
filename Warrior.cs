// Warrior.cs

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
    // Meng-override method dari base class.
    public override void UseSpecialAbility()
    {
        if (Rage >= 10)
        {
            Console.WriteLine($"{Name} menggunakan 'Power Strike' dengan amarahnya!");
            Rage -= 10;
        }
        else
        {
            Console.WriteLine($"{Name} tidak punya cukup Rage untuk 'Power Strike'.");
        }
    }
}