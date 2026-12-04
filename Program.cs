using System;
using System.IO;
using System.Text;

internal enum HasilPertarungan
{
    Lari,
    Menang,
    BerhasilTangkap
}

internal static class Program
{
    // Nilai-nilai aturan permainan disimpan terpusat supaya mudah dibaca dan diubah.
    private const int Nol = 0;
    private const int Satu = 1;
    private const int Dua = 2;
    private const int Tiga = 3;
    private const int Empat = 4;
    private const int Lima = 5;
    private const int Enam = 6;
    private const int Tujuh = 7;
    private const int Sembilan = 9;
    private const int DelapanBelas = 18;
    private const int SembilanBelas = 19;
    private const int DuaPuluh = 20;
    private const int DuaPuluhDua = 22;
    private const int EmpatPuluh = 40;
    private const int EnamPuluh = 60;
    private const int TujuhPuluh = 70;
    private const int Seratus = 100;
    private const int LevelMaksimum = Seratus;
    private const int JumlahPokemonMaksimum = Empat;
    private const int JumlahKolomHp = Dua;
    private const int KolomHpSaatIni = Nol;
    private const int KolomHpMaksimum = Satu;
    private const int LevelAwal = Satu;
    private const int LevelGym = Tujuh;
    private const int HpGym = EnamPuluh;
    private const int DamageGym = Sembilan;
    private const int DamagePerLevel = Dua;
    private const int HpPikachuDasar = DuaPuluh;
    private const int HpBulbasaurDasar = DelapanBelas;
    private const int HpCharmanderDasar = DuaPuluhDua;
    private const int HpSquirtleDasar = SembilanBelas;
    private const int DamagePikachuPertama = Enam;
    private const int DamagePikachuKedua = Empat;
    private const int DamageBulbasaur = Lima;
    private const int DamageCharmanderPertama = Tujuh;
    private const int DamageCharmanderKedua = Tiga;
    private const int DamageSquirtlePertama = Empat;
    private const int DamageSquirtleKedua = Enam;
    private const int DamageSquirtleKetiga = Dua;
    private const int JumlahBidangDataPokemon = Tiga;
    private const int PeluangTangkapRendah = DuaPuluh;
    private const int PeluangTangkapSedang = EmpatPuluh;
    private const int PeluangTangkapTinggi = TujuhPuluh;
    private const int AmbangHpTangkapTinggi = Empat;
    private const int AmbangHpTangkapSedang = Dua;
    private const int PersentaseMinimumAcak = Satu;
    private const int PersentaseMaksimumAcakEksklusif = Seratus + Satu;
    private const int LangkahSatu = Satu;
    private const int LangkahDua = Dua;
    private const int IndeksPokemonAwal = Nol;
    private const int IndeksRuteAwal = Satu;
    private const int IndeksRutePertama = Nol;

    private const string PilihanKeluar = "0";
    private const string PilihanCariPokemon = "1";
    private const string PilihanGym = "2";
    private const string PilihanLihatTim = "3";
    private const string PilihanSimpan = "4";
    private const string PilihanMuat = "5";
    private const string PilihanHeal = "6";
    private const string NamaFileSave = "save.txt";
    private const string NamaPokemonGym = "Onix";
    private const string PemisahPokemon = "|";
    private const string PemisahDataPokemon = ",";

    private static readonly string[] DaftarNama =
    {
        "Pikachu",
        "Bulbasaur",
        "Charmander",
        "Squirtle"
    };

    private static readonly int[] HpDasar =
    {
        HpPikachuDasar,
        HpBulbasaurDasar,
        HpCharmanderDasar,
        HpSquirtleDasar
    };
    private static readonly int[][] Serangan =
    {
        new[] { DamagePikachuPertama, DamagePikachuKedua },
        new[] { DamageBulbasaur },
        new[] { DamageCharmanderPertama, DamageCharmanderKedua },
        new[] { DamageSquirtlePertama, DamageSquirtleKedua, DamageSquirtleKetiga }
    };

    private static int UrutanRute = IndeksRuteAwal;

    private static void Main()
    {
        try
        {
            JalankanGame();
        }
        catch (IOException Kesalahan)
        {
            Console.WriteLine($"Terjadi masalah saat membaca atau menulis: {Kesalahan.Message}");
        }
        catch (UnauthorizedAccessException Kesalahan)
        {
            Console.WriteLine($"Akses file ditolak: {Kesalahan.Message}");
        }
        catch (InvalidOperationException Kesalahan)
        {
            Console.WriteLine($"Input konsol tidak tersedia: {Kesalahan.Message}");
        }
    }

    private static void JalankanGame()
    {
        string[] namaPokemon = new string[JumlahPokemonMaksimum];
        int[] levelPokemon = new int[JumlahPokemonMaksimum];
        int[,] hpPokemon = new int[JumlahPokemonMaksimum, JumlahKolomHp];
        int totalPokemon = TangkapPokemon(
            namaPokemon,
            levelPokemon,
            hpPokemon,
            IndeksPokemonAwal,
            DaftarNama[IndeksPokemonAwal],
            LevelAwal);

        bool gameBerjalan = true;
        while (gameBerjalan)
        {
            TampilkanMenu();
            string pilihan = BacaInput();

            switch (pilihan)
            {
                case PilihanCariPokemon:
                    totalPokemon = JalankanRute(namaPokemon, levelPokemon, hpPokemon, totalPokemon);
                    break;
                case PilihanGym:
                    TantangGym(namaPokemon, levelPokemon, hpPokemon, totalPokemon);
                    break;
                case PilihanLihatTim:
                    TampilkanTim(namaPokemon, levelPokemon, hpPokemon, totalPokemon);
                    break;
                case PilihanSimpan:
                    SimpanGame(namaPokemon, levelPokemon, hpPokemon, totalPokemon);
                    break;
                case PilihanMuat:
                    totalPokemon = MuatGame(namaPokemon, levelPokemon, hpPokemon, totalPokemon);
                    break;
                case PilihanHeal:
                    PulihkanTim(hpPokemon, totalPokemon);
                    break;
                case PilihanKeluar:
                    gameBerjalan = false;
                    Console.WriteLine("Game ditutup.");
                    break;
                default:
                    Console.WriteLine($"Pilihan tidak tersedia. Masukkan angka {PilihanKeluar} sampai {PilihanHeal}.");
                    break;
            }

            if (gameBerjalan && !Console.IsInputRedirected && !Console.IsOutputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Tekan Enter untuk kembali ke menu.");
                BacaInput();
                Console.Clear();
            }
        }
    }

    private static void TampilkanMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--- MENU UTAMA ---");
        Console.WriteLine($"{PilihanCariPokemon}. Cari Pokemon");
        Console.WriteLine($"{PilihanGym}. Gym");
        Console.WriteLine($"{PilihanLihatTim}. Lihat tim");
        Console.WriteLine($"{PilihanSimpan}. Simpan game");
        Console.WriteLine($"{PilihanMuat}. Muat game");
        Console.WriteLine($"{PilihanHeal}. Heal");
        Console.WriteLine($"{PilihanKeluar}. Keluar");
        Console.Write("Pilih: ");
    }

    // Membaca tombol satu per satu agar tidak perlu merepresentasikan input dengan nilai kosong khusus.
    private static string BacaInput()
    {
        StringBuilder masukan = new StringBuilder();
        ConsoleKeyInfo tombol;

        while (true)
        {
            tombol = Console.ReadKey(intercept: true);
            if (tombol.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return masukan.ToString();
            }

            if (tombol.Key == ConsoleKey.Backspace)
            {
                if (masukan.Length > Nol)
                {
                    masukan.Length -= LangkahSatu;
                    Console.Write("\b \b");
                }
                continue;
            }

            if (!char.IsControl(tombol.KeyChar))
            {
                masukan.Append(tombol.KeyChar);
                Console.Write(tombol.KeyChar);
            }
        }
    }

    private static int CariNama(string namaDicari)
    {
        for (int indeks = Nol; indeks < DaftarNama.Length; indeks += LangkahSatu)
        {
            if (DaftarNama[indeks] == namaDicari)
            {
                return indeks;
            }
        }
        return -LangkahSatu;
    }

    private static int CariPokemonSiap(int[,] hpPokemon, int totalPokemon)
    {
        for (int indeks = Nol; indeks < totalPokemon; indeks += LangkahSatu)
        {
            if (hpPokemon[indeks, KolomHpSaatIni] > Nol)
            {
                return indeks;
            }
        }
        Console.WriteLine("Semua Pokemon kehabisan HP. Pilih Heal dulu.");
        return -LangkahSatu;
    }

    private static void TampilkanTim(string[] namaPokemon, int[] levelPokemon, int[,] hpPokemon, int totalPokemon)
    {
        int[] urutan = new int[totalPokemon];
        for (int indeks = Nol; indeks < totalPokemon; indeks += LangkahSatu)
        {
            urutan[indeks] = indeks;
        }

        // Urutkan tim dari level tertinggi ke terendah dengan bubble sort.
        for (int putaran = Nol; putaran < totalPokemon - LangkahSatu; putaran += LangkahSatu)
        {
            for (int indeks = Nol; indeks < totalPokemon - LangkahSatu - putaran; indeks += LangkahSatu)
            {
                if (levelPokemon[urutan[indeks]] < levelPokemon[urutan[indeks + LangkahSatu]])
                {
                    int sementara = urutan[indeks];
                    urutan[indeks] = urutan[indeks + LangkahSatu];
                    urutan[indeks + LangkahSatu] = sementara;
                }
            }
        }

        int totalLevel = Nol;
        int totalHpSaatIni = Nol;
        int totalHpMaksimum = Nol;
        for (int indeks = Nol; indeks < totalPokemon; indeks += LangkahSatu)
        {
            int indeksPokemon = urutan[indeks];
            Console.WriteLine(
                $"{indeks + LangkahSatu}. {namaPokemon[indeksPokemon]} - Level {levelPokemon[indeksPokemon]} - " +
                $"HP {hpPokemon[indeksPokemon, KolomHpSaatIni]}/{hpPokemon[indeksPokemon, KolomHpMaksimum]}");
            totalLevel += levelPokemon[indeksPokemon];
            totalHpSaatIni += hpPokemon[indeksPokemon, KolomHpSaatIni];
            totalHpMaksimum += hpPokemon[indeksPokemon, KolomHpMaksimum];
        }
        Console.WriteLine($"Total level: {totalLevel} | Total HP: {totalHpSaatIni}/{totalHpMaksimum}");
    }

    private static void PulihkanTim(int[,] hpPokemon, int totalPokemon)
    {
        for (int indeks = Nol; indeks < totalPokemon; indeks += LangkahSatu)
        {
            hpPokemon[indeks, KolomHpSaatIni] = hpPokemon[indeks, KolomHpMaksimum];
        }
        Console.WriteLine("HP tim sudah penuh.");
    }

    private static int NaikkanLevel(int levelSekarang)
    {
        if (levelSekarang < LevelMaksimum)
        {
            levelSekarang += LangkahSatu;
            Console.WriteLine($"Level naik menjadi {levelSekarang}.");
        }
        return levelSekarang;
    }

    private static int HitungHpMaksimum(int indeksData, int levelSekarang)
    {
        return HpDasar[indeksData] + (levelSekarang - LangkahSatu) * DamagePerLevel;
    }

    private static void TantangGym(string[] namaPokemon, int[] levelPokemon, int[,] hpPokemon, int totalPokemon)
    {
        int indeksPokemon = CariPokemonSiap(hpPokemon, totalPokemon);
        if (indeksPokemon < Nol)
        {
            return;
        }

        Console.WriteLine($"Lawan gym: {NamaPokemonGym} level {LevelGym}.");
        HasilPertarungan hasil = Pertarungan(
            namaPokemon, levelPokemon, hpPokemon, totalPokemon,
            indeksPokemon, NamaPokemonGym, HpGym, DamageGym, false);

        if (hasil == HasilPertarungan.Menang)
        {
            Console.WriteLine("Menang melawan gym!");
            int indeksPemenang = CariPokemonSiap(hpPokemon, totalPokemon);
            if (indeksPemenang >= Nol)
            {
                int indeksData = CariNama(namaPokemon[indeksPemenang]);
                levelPokemon[indeksPemenang] = NaikkanLevel(levelPokemon[indeksPemenang]);
                hpPokemon[indeksPemenang, KolomHpMaksimum] =
                    HitungHpMaksimum(indeksData, levelPokemon[indeksPemenang]);
            }
        }
    }

    private static int JalankanRute(string[] namaPokemon, int[] levelPokemon, int[,] hpPokemon, int totalPokemon)
    {
        int indeksPokemon = CariPokemonSiap(hpPokemon, totalPokemon);
        if (indeksPokemon < Nol)
        {
            return totalPokemon;
        }

        string namaMusuh = DaftarNama[UrutanRute];
        Console.WriteLine($"Rute. {namaMusuh} liar muncul.");
        bool bolehMenangkap = totalPokemon < namaPokemon.Length;
        if (!bolehMenangkap)
        {
            Console.WriteLine("Tim sudah penuh.");
        }

        HasilPertarungan hasil = Pertarungan(
            namaPokemon, levelPokemon, hpPokemon, totalPokemon,
            indeksPokemon, namaMusuh, HpDasar[UrutanRute],
            Serangan[UrutanRute][IndeksPokemonAwal], bolehMenangkap);

        UrutanRute += LangkahSatu;
        if (UrutanRute == DaftarNama.Length)
        {
            UrutanRute = IndeksRutePertama;
        }

        if (hasil == HasilPertarungan.BerhasilTangkap)
        {
            totalPokemon = TangkapPokemon(
                namaPokemon, levelPokemon, hpPokemon, totalPokemon, namaMusuh, LevelAwal);
            Console.WriteLine($"{namaMusuh} masuk tim.");
        }
        else if (hasil == HasilPertarungan.Menang)
        {
            int indeksPemenang = CariPokemonSiap(hpPokemon, totalPokemon);
            if (indeksPemenang >= Nol)
            {
                int indeksData = CariNama(namaPokemon[indeksPemenang]);
                levelPokemon[indeksPemenang] = NaikkanLevel(levelPokemon[indeksPemenang]);
                hpPokemon[indeksPemenang, KolomHpMaksimum] =
                    HitungHpMaksimum(indeksData, levelPokemon[indeksPemenang]);
            }
        }
        return totalPokemon;
    }

    private static HasilPertarungan Pertarungan(
        string[] namaPokemon,
        int[] levelPokemon,
        int[,] hpPokemon,
        int totalPokemon,
        int indeksPokemon,
        string namaMusuh,
        int hpMusuh,
        int damageMusuh,
        bool bolehMenangkap)
    {
        int hpAwalMusuh = hpMusuh;
        while (indeksPokemon >= Nol)
        {
            string namaPemain = namaPokemon[indeksPokemon];
            int levelPemain = levelPokemon[indeksPokemon];
            int hpPemain = hpPokemon[indeksPokemon, KolomHpSaatIni];
            int[] daftarSerangan = Serangan[CariNama(namaPemain)];
            int nomorTangkap = daftarSerangan.Length + LangkahSatu;
            int pilihanMaksimum = daftarSerangan.Length;
            int peluangTangkap = PeluangTangkapRendah;

            if (bolehMenangkap)
            {
                pilihanMaksimum = nomorTangkap;
                if (hpMusuh * AmbangHpTangkapTinggi <= hpAwalMusuh)
                {
                    peluangTangkap = PeluangTangkapTinggi;
                }
                else if (hpMusuh * AmbangHpTangkapSedang <= hpAwalMusuh)
                {
                    peluangTangkap = PeluangTangkapSedang;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"{namaPemain} HP {hpPemain} | {namaMusuh} HP {hpMusuh}");
            for (int indeksSerangan = Nol; indeksSerangan < daftarSerangan.Length; indeksSerangan += LangkahSatu)
            {
                int damage = daftarSerangan[indeksSerangan] + levelPemain - LangkahSatu;
                Console.WriteLine($"{indeksSerangan + LangkahSatu}. Serang ({damage} damage)");
            }
            if (bolehMenangkap)
            {
                Console.WriteLine($"{nomorTangkap}. Tangkap ({peluangTangkap}% peluang)");
            }
            Console.WriteLine($"{PilihanKeluar}. Lari");
            Console.Write("Pilih: ");

            string masukan = BacaInput();
            if (masukan == PilihanKeluar)
            {
                return HasilPertarungan.Lari;
            }
            if (!int.TryParse(masukan, out int nomorPilihan) ||
                nomorPilihan < LangkahSatu || nomorPilihan > pilihanMaksimum)
            {
                Console.WriteLine("Pilihan tidak tersedia.");
                continue;
            }

            if (bolehMenangkap && nomorPilihan == nomorTangkap)
            {
                if (Random.Shared.Next(PersentaseMinimumAcak, PersentaseMaksimumAcakEksklusif) <= peluangTangkap)
                {
                    return HasilPertarungan.BerhasilTangkap;
                }
                Console.WriteLine("Pokemon berhasil menghindar.");
            }
            else
            {
                int damagePemain = daftarSerangan[nomorPilihan - LangkahSatu] + levelPemain - LangkahSatu;
                hpMusuh -= damagePemain;
                if (hpMusuh <= Nol)
                {
                    Console.WriteLine($"{namaMusuh} kehabisan HP.");
                    return HasilPertarungan.Menang;
                }
            }

            hpPemain -= damageMusuh;
            if (hpPemain < Nol)
            {
                hpPemain = Nol;
            }
            hpPokemon[indeksPokemon, KolomHpSaatIni] = hpPemain;
            Console.WriteLine($"{namaMusuh} membalas. HP {namaPemain} menjadi {hpPemain}.");

            if (hpPemain == Nol)
            {
                Console.WriteLine($"{namaPemain} kehabisan HP.");
                indeksPokemon = CariPokemonSiap(hpPokemon, totalPokemon);
                if (indeksPokemon >= Nol)
                {
                    Console.WriteLine($"{namaPokemon[indeksPokemon]} maju!");
                }
            }
        }
        return HasilPertarungan.Lari;
    }

    private static int TangkapPokemon(
        string[] namaPokemon,
        int[] levelPokemon,
        int[,] hpPokemon,
        int totalPokemon,
        string namaPokemonBaru,
        int levelPokemonBaru)
    {
        if (totalPokemon >= namaPokemon.Length)
        {
            return totalPokemon;
        }

        int indeksData = CariNama(namaPokemonBaru);
        if (indeksData < Nol)
        {
            throw new InvalidDataException($"Data untuk {namaPokemonBaru} tidak ditemukan.");
        }

        namaPokemon[totalPokemon] = namaPokemonBaru;
        levelPokemon[totalPokemon] = levelPokemonBaru;
        hpPokemon[totalPokemon, KolomHpMaksimum] = HitungHpMaksimum(indeksData, levelPokemonBaru);
        hpPokemon[totalPokemon, KolomHpSaatIni] = hpPokemon[totalPokemon, KolomHpMaksimum];
        return totalPokemon + LangkahSatu;
    }

    private static void SimpanGame(string[] namaPokemon, int[] levelPokemon, int[,] hpPokemon, int totalPokemon)
    {
        try
        {
            StringBuilder isiSave = new StringBuilder();
            isiSave.Append(UrutanRute);
            for (int indeks = Nol; indeks < totalPokemon; indeks += LangkahSatu)
            {
                isiSave.Append(PemisahPokemon);
                isiSave.Append(namaPokemon[indeks]);
                isiSave.Append(PemisahDataPokemon);
                isiSave.Append(levelPokemon[indeks]);
                isiSave.Append(PemisahDataPokemon);
                isiSave.Append(hpPokemon[indeks, KolomHpSaatIni]);
            }
            File.AppendAllText(NamaFileSave, isiSave.ToString() + Environment.NewLine);
            Console.WriteLine("Game berhasil disimpan.");
        }
        catch (IOException kesalahan)
        {
            Console.WriteLine($"Game tidak dapat disimpan: {kesalahan.Message}");
        }
        catch (UnauthorizedAccessException kesalahan)
        {
            Console.WriteLine($"Tidak punya izin untuk menyimpan: {kesalahan.Message}");
        }
    }

    private static int MuatGame(string[] namaPokemon, int[] levelPokemon, int[,] hpPokemon, int totalPokemon)
    {
        try
        {
            if (!File.Exists(NamaFileSave))
            {
                Console.WriteLine($"Belum ada file {NamaFileSave}.");
                return totalPokemon;
            }

            string[] barisSave = File.ReadAllLines(NamaFileSave);
            if (barisSave.Length == Nol)
            {
                throw new InvalidDataException("File save kosong.");
            }

            string isiSave = barisSave[barisSave.Length - LangkahSatu];
            if (string.IsNullOrWhiteSpace(isiSave))
            {
                throw new InvalidDataException("Data save terakhir kosong.");
            }

            string[] bagianSave = isiSave.Split(PemisahPokemon);
            if (!int.TryParse(bagianSave[IndeksPokemonAwal], out int ruteSimpan) ||
                ruteSimpan < IndeksRutePertama || ruteSimpan >= DaftarNama.Length)
            {
                throw new InvalidDataException("Nomor rute pada file save tidak valid.");
            }

            int jumlahPokemonSimpan = bagianSave.Length - LangkahSatu;
            if (jumlahPokemonSimpan < LangkahSatu || jumlahPokemonSimpan > namaPokemon.Length)
            {
                throw new InvalidDataException("Jumlah Pokemon pada file save tidak valid.");
            }

            string[] namaSimpan = new string[jumlahPokemonSimpan];
            int[] levelSimpan = new int[jumlahPokemonSimpan];
            int[,] hpSimpan = new int[jumlahPokemonSimpan, JumlahKolomHp];

            for (int indeks = Nol; indeks < jumlahPokemonSimpan; indeks += LangkahSatu)
            {
                string[] dataPokemon = bagianSave[indeks + LangkahSatu].Split(PemisahDataPokemon);
                if (dataPokemon.Length != JumlahBidangDataPokemon ||
                    !int.TryParse(dataPokemon[LangkahSatu], out int level) ||
                    level < LangkahSatu || level > LevelMaksimum ||
                    !int.TryParse(dataPokemon[Dua], out int hp) || hp < Nol)
                {
                    throw new InvalidDataException("Data Pokemon pada file save tidak valid.");
                }

                int indeksData = CariNama(dataPokemon[IndeksPokemonAwal]);
                if (indeksData < Nol || hp > HitungHpMaksimum(indeksData, level))
                {
                    throw new InvalidDataException("Nama atau HP Pokemon pada file save tidak valid.");
                }

                namaSimpan[indeks] = dataPokemon[IndeksPokemonAwal];
                levelSimpan[indeks] = level;
                hpSimpan[indeks, KolomHpSaatIni] = hp;
                hpSimpan[indeks, KolomHpMaksimum] = HitungHpMaksimum(indeksData, level);
            }

            // Data baru disalin ke permainan setelah seluruh file lolos validasi.
            Array.Clear(namaPokemon);
            Array.Clear(levelPokemon);
            Array.Clear(hpPokemon);
            for (int indeks = Nol; indeks < jumlahPokemonSimpan; indeks += LangkahSatu)
            {
                namaPokemon[indeks] = namaSimpan[indeks];
                levelPokemon[indeks] = levelSimpan[indeks];
                hpPokemon[indeks, KolomHpSaatIni] = hpSimpan[indeks, KolomHpSaatIni];
                hpPokemon[indeks, KolomHpMaksimum] = hpSimpan[indeks, KolomHpMaksimum];
            }

            UrutanRute = ruteSimpan;
            Console.WriteLine("Game berhasil dimuat.");
            return jumlahPokemonSimpan;
        }
        catch (IOException kesalahan)
        {
            Console.WriteLine($"File save tidak dapat dibaca: {kesalahan.Message}");
        }
        catch (UnauthorizedAccessException kesalahan)
        {
            Console.WriteLine($"Tidak punya izin untuk membaca file save: {kesalahan.Message}");
        }
        catch (InvalidDataException kesalahan)
        {
            Console.WriteLine($"File save bermasalah: {kesalahan.Message}");
        }
        catch (IndexOutOfRangeException kesalahan)
        {
            Console.WriteLine($"Susunan file save tidak lengkap: {kesalahan.Message}");
        }
        catch (FormatException kesalahan)
        {
            Console.WriteLine($"Format file save tidak benar: {kesalahan.Message}");
        }
        catch (OverflowException kesalahan)
        {
            Console.WriteLine($"Nilai angka pada file save terlalu besar: {kesalahan.Message}");
        }

        return totalPokemon;
    }
}
