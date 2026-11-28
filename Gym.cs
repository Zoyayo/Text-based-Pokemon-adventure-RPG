using System;

partial class Program
{
    static void Gym(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        int i = CariPkmnSiap(HPPkmn, TotalPkmn);
        if (i == -1) { return; }

        string NamaMusuh = "Onix";
        int LevelMusuh = 7;
        int HPMusuh = 60;
        Console.WriteLine($"Lawan Gym: {NamaMusuh} level {LevelMusuh}.");

        int Hasil = Pertarungan(NamaPkmn, LevelPkmn, HPPkmn, TotalPkmn,
                                i, NamaMusuh, HPMusuh,
                                9, false);
        if (Hasil == 1)
        {
            Console.WriteLine("Menang Melawan Gym!");
            i = CariPkmnSiap(HPPkmn, TotalPkmn);
            int IndeksData = CariNama(NamaPkmn[i]);
            LevelPkmn[i] = LevelUp(LevelPkmn[i]);
            HPPkmn[i, 1] = HPFull(IndeksData, LevelPkmn[i]);
        }
    }
}
