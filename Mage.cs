// Mage.cs

/// <summary>
/// Derived class lain yang mewarisi dari Character.
/// Menunjukkan Inheritance dan Overriding.
/// </summary>
// --- 4. Inheritance ---
public class Mage : Character
{
    public int Mana { get; private set; }

    public Mage(string name, int level, int health, Weapon weapon, int startingMana)
        : base(name, level, health, weapon) // Memanggil constructor base class
    {
        Mana = startingMana;
    }

    // --- 5.1. Polymorphism (Overriding) ---
    // Meng-override method dengan implementasi yang benar-benar berbeda.
    public override void UseSpecialAbility()
    {
        if (Mana >= 20)
        {
            Console.WriteLine($"{Name} merapal mantra 'Fireball'!");
            Mana -= 20;
        }
        else
        {
            Console.WriteLine($"{Name} kehabisan Mana untuk merapal 'Fireball'.");
        }
    }
}