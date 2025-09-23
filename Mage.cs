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
    public override void UseSpecialAbility(Character target)
    {
        if (Mana >= 20)
        {
            int magicDamage = Level * 5; // Damage sihir murni dari Level
            Console.WriteLine($"✨ {Name} merapal mantra 'Fireball' ke {target.Name}, memberikan {magicDamage} damage api!");

            // Terapkan damage ke target dengan tipe damage "Api"
            target.TakeDamage(magicDamage, "Api");
            
            Mana -= 20;
        }
        else
        {
            Console.WriteLine($"{Name} kehabisan Mana untuk merapal 'Fireball'.");
        }
    }
}