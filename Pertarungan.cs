using System;

partial class Program
{
    static int Pertarungan(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn,
                            int i, string NamaMusuh, int HPMusuh, int DamageMusuh,
                            bool BisaTangkap)
    {
        Random Acak = new Random();
        int HPAwalMusuh = HPMusuh;

        while (i != -1)
        {
            string NamaSaya = NamaPkmn[i];
            int LevelSaya = LevelPkmn[i];
            int HPSaya = HPPkmn[i, 0];
            int[] DamageSaya = Serangan[CariNama(NamaSaya)];
            int NomorTangkap = DamageSaya.Length + 1;
            int PilihanMaks = DamageSaya.Length;
            int PeluangTangkap = 20;
            if (BisaTangkap)
            {
                PilihanMaks = NomorTangkap;
                if (HPMusuh * 4 <= HPAwalMusuh) { PeluangTangkap = 70; }
                else if (HPMusuh * 2 <= HPAwalMusuh) { PeluangTangkap = 40; }
            }

            Console.WriteLine();
            Console.WriteLine($"{NamaSaya} HP {HPSaya} | {NamaMusuh} HP {HPMusuh}");
            for (int Serang = 0; Serang < DamageSaya.Length; Serang++)
            {
                Console.WriteLine($"{Serang + 1}. Serang ({DamageSaya[Serang] + LevelSaya - 1} damage)");
            }
            if (BisaTangkap) { Console.WriteLine($"{NomorTangkap}, Tangkap"); }
            Console.WriteLine("0, lari");
            Console.Write("Pilih: ");

            string? Pilih = Console.ReadLine();
            if (Pilih == "0" || Pilih == null) { return 0; }
            if (!int.TryParse(Pilih, out int NomorSerang) || NomorSerang < 1 || NomorSerang > PilihanMaks)
            {
                Console.WriteLine("Pilihan serangan tidak ada.");
                continue;
            }

            if (BisaTangkap && NomorSerang == NomorTangkap)
            {
                if (Acak.Next(1, 101) <= PeluangTangkap) { return 2; }
                Console.WriteLine("Pokemon lepas!");
            }
            else
            {
                HPMusuh = HPMusuh - (DamageSaya[NomorSerang - 1] + LevelSaya - 1);
                if (HPMusuh <= 0)
                {
                    Console.WriteLine($"{NamaMusuh} kehabisan HP.");
                    return 1;
                }
            }

            HPSaya = HPSaya - DamageMusuh;
            if (HPSaya < 0) { HPSaya = 0; }
            HPPkmn[i, 0] = HPSaya;
            Console.WriteLine($"{NamaMusuh} balas menyerang. HP {NamaSaya} jadi {HPSaya}.");
            if (HPSaya == 0)
            {
                Console.WriteLine($"{NamaSaya} kehabisan HP.");
                i = CariPkmnSiap(HPPkmn, TotalPkmn);
                if (i != -1) { Console.WriteLine($"{NamaPkmn[i]} maju!"); }
            }
        }

        return 0;
    }
}
