using System;

partial class Program
{
    static string[] DaftarNama = Daftar();
    static int[] HPDasar = new int[] { 20, 18, 22, 19 };

    static int[][] Serangan = new int[][]
    {
        new int[] { 6, 4 },
        new int[] { 5 },
        new int[] { 7, 3 },
        new int[] { 4, 6, 2 }
    };

    static string[] Daftar()
    {
        string[] Nama = new string[4];
        Nama[0] = "Pikachu";
        Nama[1] = "Bulbasaur";
        Nama[2] = "Charmander";
        Nama[Nama.Length - 1] = "Squirtle";
        return Nama;
    }

    static int CariNama(string NamaCari)
    {
        for (int i = 0; i < DaftarNama.Length; i++)
        {
            if (DaftarNama[i] == NamaCari) { return i; }
        }
        return -1;
    }

    static int CariPkmnSiap(int[,] HPPkmn, int TotalPkmn)
    {
        for (int i = 0; i < TotalPkmn; i++)
        {
            if (HPPkmn[i, 0] > 0) { return i; }
        }
        Console.WriteLine("Tim kehabisan HP. Pilih Heal dulu.");
        return -1;
    }

    static void Tim(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        int[] Urutan = new int[TotalPkmn];
        for (int i = 0; i < TotalPkmn; i++)
        {
            Urutan[i] = i;
        }

        for (int Putaran = 0; Putaran < TotalPkmn - 1; Putaran++)
        {
            for (int i = 0; i < TotalPkmn - 1 - Putaran; i++)
            {
                if (LevelPkmn[Urutan[i]] < LevelPkmn[Urutan[i + 1]])
                {
                    int Sementara = Urutan[i];
                    Urutan[i] = Urutan[i + 1];
                    Urutan[i + 1] = Sementara;
                }
            }
        }

        int TotalLevel = 0;
        int[] TotalHP = new int[HPPkmn.GetLength(1)];
        for (int i = 0; i < TotalPkmn; i++)
        {
            int IndeksTim = Urutan[i];
            Console.WriteLine($"{i + 1}. {NamaPkmn[IndeksTim]} - Level {LevelPkmn[IndeksTim]} - HP {HPPkmn[IndeksTim, 0]}/{HPPkmn[IndeksTim, 1]}");

            TotalLevel = TotalLevel + LevelPkmn[IndeksTim];
            for (int Kolom = 0; Kolom < HPPkmn.GetLength(1); Kolom++)
            {
                TotalHP[Kolom] = TotalHP[Kolom] + HPPkmn[IndeksTim, Kolom];
            }
        }
        Console.WriteLine($"Total level: {TotalLevel} | Total HP: {TotalHP[0]}/{TotalHP[1]}");
    }
}
