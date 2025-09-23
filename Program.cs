using System;

class Program
{
    static void Main(string[] args)
    {
        // --- Tahap Setup (Sama seperti sebelumnya) ---
        Weapon greatSword = new Weapon("Excalibur", 50);
        Weapon magicStaff = new Weapon("Staff of Wisdom", 25);

        Warrior arthur = new Warrior("Arthur", 10, 200, greatSword, 30);
        Mage merlin = new Mage("Merlin", 12, 120, magicStaff, 50);

        Console.WriteLine("--- Selamat Datang di Arena RPG Interaktif! ---");
        Console.WriteLine("Karakter telah siap bertarung.");

        // --- Game Loop Interaktif Dimulai ---
        while (true) // Loop ini akan berjalan terus menerus
        {
            // Menampilkan menu pilihan untuk user
            Console.WriteLine("\n=== Pilih Aksi Anda ===");
            Console.WriteLine("1. Tampilkan Status Arthur");
            Console.WriteLine("2. Tampilkan Status Merlin");
            Console.WriteLine("3. Arthur Gunakan Kemampuan Spesial (Target: Merlin)");
            Console.WriteLine("4. Merlin Gunakan Kemampuan Spesial (Target: Arthur)");
            Console.WriteLine("5. Arthur Serang Merlin!");
            Console.WriteLine("q. Keluar dari Program");
            Console.Write("Pilihan Anda: ");

            // Membaca input yang diketik oleh user
            string input = Console.ReadLine();
            Console.WriteLine(); // Memberi baris baru agar rapi

            // Memproses pilihan user menggunakan switch statement
            switch (input)
            {
                case "1":
                    Console.WriteLine("--- Status Arthur ---");
                    arthur.DisplayStatus();
                    break;

                case "2":
                    Console.WriteLine("--- Status Merlin ---");
                    merlin.DisplayStatus();
                    break;

                case "3":
                    arthur.UseSpecialAbility(merlin);
                    break;

                case "4":
                    merlin.UseSpecialAbility(arthur);
                    break;
                
                case "5":
                    Console.WriteLine($"⚔️ {arthur.Name} menyerang {merlin.Name} dengan {arthur.EquippedWeapon.Name}!");
                    merlin.TakeDamage(arthur.EquippedWeapon.Damage, "Fisik");
                    break;

                case "q":
                case "Q":
                    Console.WriteLine("Terima kasih telah bermain! Sampai jumpa.");
                    return; // Perintah untuk keluar dari program

                default:
                    Console.WriteLine("⚠️ Perintah tidak valid. Silakan pilih dari menu.");
                    break;
            }
        }
    }
}