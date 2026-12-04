using System;
using System.IO;

class Program
{
    const int PeluangTangkapRendah = 20;
    const int PeluangTangkapSedang = 40;
    const int PeluangTangkapTinggi = 70;

    static void Main()
    {
        string[] NamaPkmn = new string[4];
        for (int i = 0; i < NamaPkmn.Length; i++) { NamaPkmn[i] = ""; }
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
                    Jalan = false;
                    Console.WriteLine("Game ditutup.");
                    break;
                default:
                    Console.WriteLine("Pilihan menu tidak tersedia.");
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
    static void Heal(int[,] HPPkmn, int TotalPkmn)
    {
        for (int i = 0; i < TotalPkmn; i++)
        {
            HPPkmn[i, 0] = HPPkmn[i, 1];
        }
        Console.WriteLine("HP tim sudah penuh.");
    }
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
            int PeluangTangkap = PeluangTangkapRendah;
            if (BisaTangkap)
            {
                PilihanMaks = NomorTangkap;
                if (HPMusuh * 4 <= HPAwalMusuh) { PeluangTangkap = PeluangTangkapTinggi; }
                else if (HPMusuh * 2 <= HPAwalMusuh) { PeluangTangkap = PeluangTangkapSedang; }
            }

            Console.WriteLine();
            Console.WriteLine($"{NamaSaya} HP {HPSaya} | {NamaMusuh} HP {HPMusuh}");
            for (int Serang = 0; Serang < DamageSaya.Length; Serang++)
            {
                Console.WriteLine($"{Serang + 1}. Serang ({DamageSaya[Serang] + LevelSaya - 1} damage)");
            }
            if (BisaTangkap) { Console.WriteLine($"{NomorTangkap}, Tangkap"); }
            Console.WriteLine("0" + ", lari");
            Console.Write("Pilih: ");

            string Pilih = Console.ReadLine() + "";
            if (Pilih == "0") { return 0; }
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
    static int UrutanRute = 1;

    static int JalanRute1(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        int i = CariPkmnSiap(HPPkmn, TotalPkmn);
        if (i == -1) { return TotalPkmn; }

        string NamaMusuh = DaftarNama[UrutanRute];
        Console.WriteLine("Rute satu. " + NamaMusuh + " liar muncul.");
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
    const string FileSave = "save.txt";

    static void SaveFile(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        try
        {
        string Baris = Convert.ToString(UrutanRute);
        for (int i = 0; i < TotalPkmn; i++)
        {
            Baris = Baris + "|" + NamaPkmn[i] + "," + LevelPkmn[i] + "," + HPPkmn[i, 0];
        }
        File.AppendAllText(FileSave, Baris + Environment.NewLine);
        Console.WriteLine("Game disimpan.");

        }
        catch (IOException Kesalahan) { Console.WriteLine("Game gagal disimpan: " + Kesalahan.Message); }
        catch (UnauthorizedAccessException Kesalahan) { Console.WriteLine("Tidak memiliki izin menyimpan: " + Kesalahan.Message); }
    }

    static int LoadFile(string[] NamaPkmn, int[] LevelPkmn, int[,] HPPkmn, int TotalPkmn)
    {
        try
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
        for (int i = 0; i < NamaSimpan.Length; i++) { NamaSimpan[i] = ""; }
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
        catch (IOException Kesalahan) { Console.WriteLine("File save gagal dibaca: " + Kesalahan.Message); return TotalPkmn; }
        catch (UnauthorizedAccessException Kesalahan) { Console.WriteLine("Tidak memiliki izin membaca save: " + Kesalahan.Message); return TotalPkmn; }
        catch (IndexOutOfRangeException Kesalahan) { Console.WriteLine("Data save tidak lengkap: " + Kesalahan.Message); return TotalPkmn; }
    }
}
