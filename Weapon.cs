// Weapon.cs

/// <summary>
/// Class ini merepresentasikan senjata.
/// Digunakan untuk menunjukkan konsep Composition.
/// </summary>
public class Weapon
{
    public string Name { get; private set; }
    public int Damage { get; private set; }

    /// <summary>
    /// Constructor untuk class Weapon.
    /// </summary>
    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"   -> Senjata: {Name} (Damage: {Damage})");
    }
}