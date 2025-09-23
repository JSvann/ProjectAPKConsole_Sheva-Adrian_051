/// <summary>
/// Ini adalah Base Class untuk semua karakter game.
/// Menunjukkan: Encapsulation, Overloading, dan persiapan Overriding.
/// </summary>
public class Character
{
    // --- 3. Encapsulation & Data Hiding ---
    private int _health;

    public string Name { get; private set; }
    public int Level { get; private set; }
    public int Health
    {
        get { return _health; }
        protected set // 'protected' agar bisa diubah oleh class turunan
        {
            _health = value < 0 ? 0 : value;
        }
    }

    // --- 6. Composition ---
    // Setiap karakter 'memiliki sebuah' Weapon.
    public Weapon EquippedWeapon { get; set; }

    // --- 2. Constructor ---
    public Character(string name, int level, int health, Weapon weapon)
    {
        Name = name;
        Level = level;
        Health = health;
        EquippedWeapon = weapon;
    }

    // --- 5.2. Polymorphism (Overloading) ---
    // Method TakeDamage() pertama dengan 1 parameter.
    public void TakeDamage(int damageAmount)
    {
        Health -= damageAmount;
        Console.WriteLine($"{Name} menerima {damageAmount} damage, sisa HP: {Health}");
    }

    // Method TakeDamage() kedua dengan 2 parameter (nama sama, parameter beda).
    public void TakeDamage(int damageAmount, string damageType)
    {
        Console.WriteLine($"{Name} menerima {damageAmount} damage tipe '{damageType}'.");
        TakeDamage(damageAmount); // Memanggil overload pertama
    }
    
    // --- 5.1. Polymorphism (Overriding) ---
    // Dibuat 'virtual' agar bisa di-override oleh class turunan.
    public virtual void UseSpecialAbility(Character target)
    {
        Console.WriteLine($"{Name} tidak punya kemampuan spesial untuk digunakan pada {target.Name}.");
    }
    
    public void DisplayStatus()
    {
        Console.WriteLine($"Status: {Name} | Level: {Level} | HP: {Health}");
        EquippedWeapon.DisplayInfo();
    }
}