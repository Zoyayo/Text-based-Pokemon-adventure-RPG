using System;

partial class Program
{
    const int LevelMaks = 100;

    static int LevelUp(int LevelSkrg)
    {
        if (LevelSkrg < LevelMaks)
        {
            LevelSkrg = LevelSkrg + 1;
            Console.WriteLine($"Level naik jadi {LevelSkrg}.");
        }
        return LevelSkrg;
    }

    static int HPFull(int IndeksData, int LevelSkrg)
    {
        return HPDasar[IndeksData] + (LevelSkrg - 1) * 2;
    }
}
