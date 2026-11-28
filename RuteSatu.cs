using System;

partial class Program
{
    static int UrutanRute = 1;

    static int JalanRute1(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        int i = CariPkmnSiap(HPPkmn, TotalPkmn);
        if (i == -1) { return TotalPkmn; }

        string NamaMusuh = DaftarNama[UrutanRute];
        Console.WriteLine($"Rute 1. {NamaMusuh} liar muncul.");
        bool BisaTangkap = TotalPkmn < NamaPkmn.Length;
        if (!BisaTangkap) { Console.WriteLine("Tim penuh."); }

        int Hasil = Pertarungan(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn,
                                i, NamaMusuh, HPDasar[UrutanRute],
                                Serangan[UrutanRute][0], BisaTangkap);
        UrutanRute = UrutanRute + 1;
        if (UrutanRute == DaftarNama.Length) { UrutanRute = 0; }

        if (Hasil == 2)
        {
            TotalPkmn = Menangkap(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn, NamaMusuh, 1);
            Console.WriteLine($"{NamaMusuh} masuk tim.");
        }
        else if (Hasil == 1)
        {
            i = CariPkmnSiap(HPPkmn, TotalPkmn);
            int IndeksData = CariNama(NamaPkmn[i]);
            LevelPkmn[i] = LevelUp(LevelPkmn[i]);
            HPPkmn[i, 1] = HPFull(IndeksData, LevelPkmn[i]);
        }
        return TotalPkmn;
    }
}
