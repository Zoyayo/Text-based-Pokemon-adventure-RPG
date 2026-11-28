using System;

partial class Program
{
    static void Heal(int[,] HPPkmn, int TotalPkmn)
    {
        for (int i = 0; i < TotalPkmn; i++)
        {
            HPPkmn[i, 0] = HPPkmn[i, 1];
        }
        Console.WriteLine("HP tim sudah penuh.");
    }
}
