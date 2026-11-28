partial class Program
{
    static int Menangkap(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn,
                         string NamaMusuh, int LevelMusuh)
    {
        if (TotalPkmn >= NamaPkmn.Length) { return TotalPkmn; }

        int IndeksData = CariNama(NamaMusuh);
        NamaPkmn[TotalPkmn] = NamaMusuh;
        LevelPkmn[TotalPkmn] = LevelMusuh;
        HPPkmn[TotalPkmn, 1] = HPFull(IndeksData, LevelMusuh);
        HPPkmn[TotalPkmn, 0] = HPPkmn[TotalPkmn, 1];
        return TotalPkmn + 1;
    }
}
