using System;

partial class Program
{
    static void Main()
    {
        string[] NamaPkmn = new string[4];
        int[] LevelPkmn = new int[NamaPkmn.Length];
        int[,] HPPkmn = new int[NamaPkmn.Length, 2];
        int TotalPkmn = Menangkap(NamaPkmn, LevelPkmn, HPPkmn, 0, DaftarNama[0], 1);

        bool Jalan = true;
        while (Jalan)
        {
            Console.WriteLine();
            Console.WriteLine("--- MENU UTAMA ---");
            Console.WriteLine("1. Cari Pokemon");
            Console.WriteLine("2. Gym");
            Console.WriteLine("3. tim");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Load");
            Console.WriteLine("6. Heal");
            Console.WriteLine("0. Quit");
            Console.Write("Pilih: ");

            switch (Console.ReadLine())
            {
                case "1":
                    TotalPkmn = JalanRute1(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn);
                    break;
                case "2":
                    Gym(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn);
                    break;
                case "3":
                    Tim(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn);
                    break;
                case "4":
                    SaveFile(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn);
                    break;
                case "5":
                    TotalPkmn = LoadFile(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn);
                    break;
                case "6":
                    Heal(HPPkmn, TotalPkmn);
                    break;
                case "0":
                case null:
                    Jalan = false;
                    Console.WriteLine("Game ditutup.");
                    break;
                default:
                    Console.WriteLine("Hanya ada pilihan 0 sampai 6.");
                    break;
            }

            if (Jalan && !Console.IsInputRedirected && !Console.IsOutputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Tekan Enter untuk kembali ke menu.");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
