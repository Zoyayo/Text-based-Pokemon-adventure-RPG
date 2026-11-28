using System;
using System.IO;

partial class Program
{
    const string FileSave = "save.txt";

    static void SaveFile(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        string Baris = Convert.ToString(UrutanRute);
        for (int i = 0; i < TotalPkmn; i++)
        {
            Baris = Baris + $"|{NamaPkmn[i]},{LevelPkmn[i]},{HPPkmn[i, 0]}";
        }
        File.AppendAllText(FileSave, Baris + Environment.NewLine);
        Console.WriteLine("Game disimpan.");
    }

    static int LoadFile(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        if (!File.Exists(FileSave))
        {
            Console.WriteLine($"Belum ada {FileSave}.");
            return TotalPkmn;
        }

        string[] SemuaBaris = File.ReadAllLines(FileSave);
        if (SemuaBaris.Length == 0)
        {
            Console.WriteLine("File save kosong.");
            return TotalPkmn;
        }

        string[] Isi = SemuaBaris[SemuaBaris.Length - 1].Split('|');
        int JumlahSimpan = Isi.Length - 1;
        if (JumlahSimpan < 1 || JumlahSimpan > NamaPkmn.Length ||
            !int.TryParse(Isi[0], out int RuteSimpan) || RuteSimpan < 0 || RuteSimpan >= DaftarNama.Length)
        {
            Console.WriteLine("Isi file save tidak sesuai.");
            return TotalPkmn;
        }

        string[] NamaSimpan = new string[JumlahSimpan];
        int[] LevelSimpan = new int[JumlahSimpan];
        int[,] HPSimpan = new int[JumlahSimpan, 2];
        for (int i = 0; i < JumlahSimpan; i++)
        {
            string[] Bagian = Isi[i + 1].Split(',');
            if (Bagian.Length != 3 ||
                !int.TryParse(Bagian[1], out int Level) || Level < 1 || Level > LevelMaks ||
                !int.TryParse(Bagian[2], out int HP) || HP < 0)
            {
                Console.WriteLine("Isi file save tidak sesuai.");
                return TotalPkmn;
            }

            int IndeksData = CariNama(Bagian[0]);
            if (IndeksData == -1 || HP > HPFull(IndeksData, Level))
            {
                Console.WriteLine("Nama atau HP di file save tidak sesuai.");
                return TotalPkmn;
            }

            NamaSimpan[i] = Bagian[0];
            LevelSimpan[i] = Level;
            HPSimpan[i, 0] = HP;
            HPSimpan[i, 1] = HPFull(IndeksData, Level);
        }

        for (int i = 0; i < JumlahSimpan; i++)
        {
            NamaPkmn[i] = NamaSimpan[i];
            LevelPkmn[i] = LevelSimpan[i];
            HPPkmn[i, 0] = HPSimpan[i, 0];
            HPPkmn[i, 1] = HPSimpan[i, 1];
        }
        UrutanRute = RuteSimpan;
        Console.WriteLine("Game dimuat.");
        return JumlahSimpan;
    }
}
