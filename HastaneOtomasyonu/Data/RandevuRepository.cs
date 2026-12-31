using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu.Data
{
    public class RandevuRepository
    {
        private readonly string _connectionString;

        public RandevuRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HastaneRandevuDB"]?.ConnectionString
                ?? @"Server=(localdb)\MSSQLLocalDB;Database=HastaneRandevuDB;Integrated Security=True;TrustServerCertificate=True;";
        }

        public void EnsureDatabaseInitialized()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string targetDb = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "HastaneRandevuDB" : builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var masterConn = new SqlConnection(builder.ConnectionString))
            {
                masterConn.Open();
                string createDbSql = @"
                    IF DB_ID(@dbName) IS NULL
                    BEGIN
                        DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@dbName);
                        EXEC(@sql);
                    END";
                using (var cmd = new SqlCommand(createDbSql, masterConn))
                {
                    cmd.Parameters.AddWithValue("@dbName", targetDb);
                    cmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string schemaSql = @"
                    IF OBJECT_ID('dbo.Hastalar', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Hastalar (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            TcKimlikNo CHAR(11) NOT NULL UNIQUE,
                            Ad NVARCHAR(50) NOT NULL,
                            Soyad NVARCHAR(50) NOT NULL,
                            DogumTarihi DATE NOT NULL,
                            Cinsiyet NVARCHAR(10) NOT NULL,
                            Boy INT NULL,
                            Kilo INT NULL,
                            Telefon NVARCHAR(20) NULL,
                            Eposta NVARCHAR(100) NULL,
                            SifreHash NVARCHAR(128) NOT NULL,
                            KayitTarihi DATETIME NOT NULL DEFAULT GETDATE()
                        );
                    END
                    ELSE
                    BEGIN
                        IF COL_LENGTH('dbo.Hastalar', 'Boy') IS NULL ALTER TABLE dbo.Hastalar ADD Boy INT NULL;
                        IF COL_LENGTH('dbo.Hastalar', 'Kilo') IS NULL ALTER TABLE dbo.Hastalar ADD Kilo INT NULL;
                    END

                    IF OBJECT_ID('dbo.Hastaneler', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Hastaneler (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Il NVARCHAR(50) NOT NULL,
                            Ilce NVARCHAR(50) NOT NULL,
                            Ad NVARCHAR(150) NOT NULL
                        );
                    END

                    IF OBJECT_ID('dbo.Poliklinikler', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Poliklinikler (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Ad NVARCHAR(100) NOT NULL UNIQUE
                        );
                    END

                    IF OBJECT_ID('dbo.Doktorlar', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Doktorlar (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            HastaneId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hastaneler(Id),
                            PoliklinikId INT NOT NULL FOREIGN KEY REFERENCES dbo.Poliklinikler(Id),
                            Unvan NVARCHAR(30) NOT NULL,
                            AdSoyad NVARCHAR(100) NOT NULL,
                            KullaniciKodu NVARCHAR(20) NULL,
                            SifreHash NVARCHAR(128) NULL,
                            Aktif BIT NOT NULL DEFAULT 1
                        );
                    END
                    ELSE
                    BEGIN
                        IF COL_LENGTH('dbo.Doktorlar', 'KullaniciKodu') IS NULL ALTER TABLE dbo.Doktorlar ADD KullaniciKodu NVARCHAR(20) NULL;
                        IF COL_LENGTH('dbo.Doktorlar', 'SifreHash') IS NULL ALTER TABLE dbo.Doktorlar ADD SifreHash NVARCHAR(128) NULL;
                    END

                    IF OBJECT_ID('dbo.Randevular', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Randevular (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            HastaId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hastalar(Id),
                            DoktorId INT NOT NULL FOREIGN KEY REFERENCES dbo.Doktorlar(Id),
                            RandevuTarihi DATE NOT NULL,
                            RandevuSaati NVARCHAR(5) NOT NULL,
                            Durum NVARCHAR(20) NOT NULL DEFAULT N'Aktif',
                            Notlar NVARCHAR(250) NULL,
                            OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE()
                        );
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Randevular_AktifSlot' AND object_id = OBJECT_ID('dbo.Randevular'))
                    BEGIN
                        CREATE UNIQUE INDEX UX_Randevular_AktifSlot
                        ON dbo.Randevular (DoktorId, RandevuTarihi, RandevuSaati)
                        WHERE Durum = N'Aktif';
                    END

                    IF NOT EXISTS (SELECT 1 FROM dbo.Hastaneler)
                    BEGIN
                        INSERT INTO dbo.Hastaneler (Il, Ilce, Ad) VALUES
                        (N'İstanbul', N'Kadıköy', N'DEMİRMED Kadıköy Hastanesi'),
                        (N'İstanbul', N'Nişantaşı', N'DEMİRMED Nişantaşı Tıp Merkezi'),
                        (N'Ankara', N'Çankaya', N'DEMİRMED Ankara Hastanesi'),
                        (N'İzmir', N'Konak', N'DEMİRMED İzmir Hastanesi');
                    END

                    IF NOT EXISTS (SELECT 1 FROM dbo.Poliklinikler)
                    BEGIN
                        INSERT INTO dbo.Poliklinikler (Ad) VALUES
                        (N'Beyin ve Sinir Cerrahisi'),
                        (N'Dahiliye (İç Hastalıkları)'),
                        (N'Kardiyoloji'),
                        (N'Göz Hastalıkları'),
                        (N'Ortopedi ve Travmatoloji'),
                        (N'Dermatoloji (Cildiye)');
                    END

                    IF NOT EXISTS (SELECT 1 FROM dbo.Doktorlar)
                    BEGIN
                        INSERT INTO dbo.Doktorlar (HastaneId, PoliklinikId, Unvan, AdSoyad) VALUES
                        (1, 1, N'Op. Dr.', N'Ali Aslan'),
                        (1, 2, N'Uzm. Dr.', N'Ayşe Yılmaz'),
                        (1, 3, N'Prof. Dr.', N'Kemal Demir'),
                        (2, 4, N'Op. Dr.', N'Zeynep Arslan'),
                        (2, 5, N'Op. Dr.', N'Burak Çelik'),
                        (3, 2, N'Uzm. Dr.', N'Canan Aydın'),
                        (3, 6, N'Uzm. Dr.', N'Selin Yıldız'),
                        (4, 1, N'Doç. Dr.', N'Murat Aksoy');
                    END";

                using (var cmd = new SqlCommand(schemaSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // 81 il ve tum MHRS polikliniklerini eksikse tamamla
                SeedProvincesClinicsAndDoctors(conn);

                // Doktor giris kodlari yoksa ata
                string defaultDocHash = SecurityHelper.HashPassword("123456");
                const string updateDocSql = @"
                    UPDATE dbo.Doktorlar
                    SET KullaniciKodu = CONCAT(N'DR', 100 + Id),
                        SifreHash = @hash
                    WHERE KullaniciKodu IS NULL OR SifreHash IS NULL";
                using (var docCmd = new SqlCommand(updateDocSql, conn))
                {
                    docCmd.Parameters.AddWithValue("@hash", defaultDocHash);
                    docCmd.ExecuteNonQuery();
                }

                // Demo hasta yoksa ekle (TC: 11111111110, Sifre: 123456)
                const string checkDemoSql = "SELECT COUNT(1) FROM dbo.Hastalar WHERE TcKimlikNo = @tc";
                using (var checkCmd = new SqlCommand(checkDemoSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@tc", "11111111110");
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0)
                    {
                        const string insertDemoSql = @"
                            INSERT INTO dbo.Hastalar (TcKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Boy, Kilo, Telefon, Eposta, SifreHash)
                            VALUES (@tc, @ad, @soyad, @dogum, @cinsiyet, @boy, @kilo, @tel, @eposta, @hash)";
                        using (var insCmd = new SqlCommand(insertDemoSql, conn))
                        {
                            insCmd.Parameters.AddWithValue("@tc", "11111111110");
                            insCmd.Parameters.AddWithValue("@ad", "Kardelen");
                            insCmd.Parameters.AddWithValue("@soyad", "Demir");
                            insCmd.Parameters.AddWithValue("@dogum", new DateTime(2003, 9, 3));
                            insCmd.Parameters.AddWithValue("@cinsiyet", "Kadın");
                            insCmd.Parameters.AddWithValue("@boy", 172);
                            insCmd.Parameters.AddWithValue("@kilo", 68);
                            insCmd.Parameters.AddWithValue("@tel", "05383860423");
                            insCmd.Parameters.AddWithValue("@eposta", "kardelen.demir@ornek.com");
                            insCmd.Parameters.AddWithValue("@hash", SecurityHelper.HashPassword("123456"));
                            insCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public Hasta GirisYap(string tcKimlikNo, string sifre)
        {
            string hash = SecurityHelper.HashPassword(sifre);
            const string sql = @"
                SELECT Id, TcKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Boy, Kilo, Telefon, Eposta
                FROM dbo.Hastalar
                WHERE TcKimlikNo = @tc AND SifreHash = @hash";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@tc", tcKimlikNo);
                cmd.Parameters.AddWithValue("@hash", hash);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new Hasta
                    {
                        Id = reader.GetInt32(0),
                        TcKimlikNo = reader.GetString(1),
                        Ad = reader.GetString(2),
                        Soyad = reader.GetString(3),
                        DogumTarihi = reader.GetDateTime(4),
                        Cinsiyet = reader.GetString(5),
                        Boy = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                        Kilo = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7),
                        Telefon = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                        Eposta = reader.IsDBNull(9) ? string.Empty : reader.GetString(9)
                    };
                }
            }
        }

        public Doktor DoktorGirisYap(string kullaniciKodu, string sifre)
        {
            string hash = SecurityHelper.HashPassword(sifre);
            const string sql = @"
                SELECT d.Id, d.HastaneId, d.PoliklinikId, d.Unvan, d.AdSoyad, d.KullaniciKodu, h.Ad, p.Ad
                FROM dbo.Doktorlar d
                INNER JOIN dbo.Hastaneler h ON h.Id = d.HastaneId
                INNER JOIN dbo.Poliklinikler p ON p.Id = d.PoliklinikId
                WHERE UPPER(d.KullaniciKodu) = UPPER(@kod) AND d.SifreHash = @hash AND d.Aktif = 1";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kod", kullaniciKodu.Trim());
                cmd.Parameters.AddWithValue("@hash", hash);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new Doktor
                    {
                        Id = reader.GetInt32(0),
                        HastaneId = reader.GetInt32(1),
                        PoliklinikId = reader.GetInt32(2),
                        Unvan = reader.GetString(3),
                        AdSoyad = reader.GetString(4),
                        KullaniciKodu = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        HastaneAd = reader.GetString(6),
                        PoliklinikAd = reader.GetString(7)
                    };
                }
            }
        }

        public bool TcKayitliMi(string tcKimlikNo)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Hastalar WHERE TcKimlikNo = @tc";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@tc", tcKimlikNo);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void HastaKaydet(Hasta hasta, string sifre)
        {
            const string sql = @"
                INSERT INTO dbo.Hastalar (TcKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Boy, Kilo, Telefon, Eposta, SifreHash)
                VALUES (@tc, @ad, @soyad, @dogum, @cinsiyet, @boy, @kilo, @tel, @eposta, @hash)";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@tc", hasta.TcKimlikNo);
                cmd.Parameters.AddWithValue("@ad", hasta.Ad);
                cmd.Parameters.AddWithValue("@soyad", hasta.Soyad);
                cmd.Parameters.AddWithValue("@dogum", hasta.DogumTarihi.Date);
                cmd.Parameters.AddWithValue("@cinsiyet", hasta.Cinsiyet);
                cmd.Parameters.AddWithValue("@boy", (object)hasta.Boy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@kilo", (object)hasta.Kilo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tel", (object)hasta.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@eposta", (object)hasta.Eposta ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hash", SecurityHelper.HashPassword(sifre));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void HastaProfilGuncelle(int hastaId, string telefon, string eposta, int? boy, int? kilo)
        {
            const string sql = "UPDATE dbo.Hastalar SET Telefon = @tel, Eposta = @eposta, Boy = @boy, Kilo = @kilo WHERE Id = @id";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", hastaId);
                cmd.Parameters.AddWithValue("@tel", (object)telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@eposta", (object)eposta ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@boy", (object)boy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@kilo", (object)kilo ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<string> IlleriGetir()
        {
            var list = new List<string>();
            const string sql = "SELECT DISTINCT Il FROM dbo.Hastaneler ORDER BY Il";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(reader.GetString(0));
                }
            }
            return list;
        }

        public List<Hastane> HastaneleriGetir(string il)
        {
            var list = new List<Hastane>();
            const string sql = "SELECT Id, Il, Ilce, Ad FROM dbo.Hastaneler WHERE Il = @il ORDER BY Ad";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@il", il);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Hastane
                        {
                            Id = reader.GetInt32(0),
                            Il = reader.GetString(1),
                            Ilce = reader.GetString(2),
                            Ad = reader.GetString(3)
                        });
                    }
                }
            }
            return list;
        }

        public List<Poliklinik> PoliklinikleriGetir(int hastaneId)
        {
            var list = new List<Poliklinik>();
            const string sql = @"
                SELECT DISTINCT p.Id, p.Ad
                FROM dbo.Poliklinikler p
                INNER JOIN dbo.Doktorlar d ON d.PoliklinikId = p.Id
                WHERE d.HastaneId = @hastaneId AND d.Aktif = 1
                ORDER BY p.Ad";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hastaneId", hastaneId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Poliklinik
                        {
                            Id = reader.GetInt32(0),
                            Ad = reader.GetString(1)
                        });
                    }
                }
            }
            return list;
        }

        public List<Doktor> DoktorlariGetir(int hastaneId, int poliklinikId)
        {
            var list = new List<Doktor>();
            const string sql = @"
                SELECT Id, HastaneId, PoliklinikId, Unvan, AdSoyad
                FROM dbo.Doktorlar
                WHERE HastaneId = @hastaneId AND PoliklinikId = @poliklinikId AND Aktif = 1
                ORDER BY AdSoyad";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hastaneId", hastaneId);
                cmd.Parameters.AddWithValue("@poliklinikId", poliklinikId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Doktor
                        {
                            Id = reader.GetInt32(0),
                            HastaneId = reader.GetInt32(1),
                            PoliklinikId = reader.GetInt32(2),
                            Unvan = reader.GetString(3),
                            AdSoyad = reader.GetString(4)
                        });
                    }
                }
            }
            return list;
        }

        public HashSet<string> DoluSaatleriGetir(int doktorId, DateTime tarih)
        {
            var doluSaatler = new HashSet<string>();
            const string sql = @"
                SELECT RandevuSaati
                FROM dbo.Randevular
                WHERE DoktorId = @doktorId AND RandevuTarihi = @tarih AND Durum = N'Aktif'";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@doktorId", doktorId);
                cmd.Parameters.AddWithValue("@tarih", tarih.Date);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        doluSaatler.Add(reader.GetString(0));
                }
            }
            return doluSaatler;
        }

        public bool HastaAyniGunPoliklinikRandevusuVarMi(int hastaId, int poliklinikId, DateTime tarih)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Randevular r
                INNER JOIN dbo.Doktorlar d ON d.Id = r.DoktorId
                WHERE r.HastaId = @hastaId
                  AND d.PoliklinikId = @poliklinikId
                  AND r.RandevuTarihi = @tarih
                  AND r.Durum = N'Aktif'";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hastaId", hastaId);
                cmd.Parameters.AddWithValue("@poliklinikId", poliklinikId);
                cmd.Parameters.AddWithValue("@tarih", tarih.Date);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void RandevuOlustur(int hastaId, int doktorId, DateTime tarih, string saat, string notlar)
        {
            const string sql = @"
                INSERT INTO dbo.Randevular (HastaId, DoktorId, RandevuTarihi, RandevuSaati, Durum, Notlar)
                VALUES (@hastaId, @doktorId, @tarih, @saat, N'Aktif', @notlar)";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hastaId", hastaId);
                cmd.Parameters.AddWithValue("@doktorId", doktorId);
                cmd.Parameters.AddWithValue("@tarih", tarih.Date);
                cmd.Parameters.AddWithValue("@saat", saat);
                cmd.Parameters.AddWithValue("@notlar", string.IsNullOrWhiteSpace(notlar) ? (object)DBNull.Value : notlar.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<RandevuDetay> HastaRandevulariniGetir(int hastaId)
        {
            var list = new List<RandevuDetay>();
            const string sql = @"
                SELECT r.Id, r.HastaId, r.DoktorId, h.Il, h.Ad AS HastaneAd,
                       p.Ad AS PoliklinikAd, (d.Unvan + N' ' + d.AdSoyad) AS DoktorTamAd,
                       r.RandevuTarihi, r.RandevuSaati, r.Durum, r.Notlar, r.OlusturmaTarihi
                FROM dbo.Randevular r
                INNER JOIN dbo.Doktorlar d ON d.Id = r.DoktorId
                INNER JOIN dbo.Hastaneler h ON h.Id = d.HastaneId
                INNER JOIN dbo.Poliklinikler p ON p.Id = d.PoliklinikId
                WHERE r.HastaId = @hastaId
                ORDER BY r.RandevuTarihi DESC, r.RandevuSaati DESC";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hastaId", hastaId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RandevuDetay
                        {
                            Id = reader.GetInt32(0),
                            HastaId = reader.GetInt32(1),
                            DoktorId = reader.GetInt32(2),
                            Il = reader.GetString(3),
                            HastaneAd = reader.GetString(4),
                            PoliklinikAd = reader.GetString(5),
                            DoktorTamAd = reader.GetString(6),
                            RandevuTarihi = reader.GetDateTime(7),
                            RandevuSaati = reader.GetString(8),
                            Durum = reader.GetString(9),
                            Notlar = reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                            OlusturmaTarihi = reader.GetDateTime(11)
                        });
                    }
                }
            }
            return list;
        }

        public List<RandevuDetay> DoktorRandevulariniGetir(int doktorId)
        {
            var list = new List<RandevuDetay>();
            const string sql = @"
                SELECT r.Id, r.HastaId, r.DoktorId, (ha.Ad + N' ' + ha.Soyad) AS HastaTamAd, ha.TcKimlikNo,
                       h.Ad AS HastaneAd, p.Ad AS PoliklinikAd,
                       r.RandevuTarihi, r.RandevuSaati, r.Durum, r.Notlar, r.OlusturmaTarihi
                FROM dbo.Randevular r
                INNER JOIN dbo.Hastalar ha ON ha.Id = r.HastaId
                INNER JOIN dbo.Doktorlar d ON d.Id = r.DoktorId
                INNER JOIN dbo.Hastaneler h ON h.Id = d.HastaneId
                INNER JOIN dbo.Poliklinikler p ON p.Id = d.PoliklinikId
                WHERE r.DoktorId = @doktorId
                ORDER BY r.RandevuTarihi DESC, r.RandevuSaati DESC";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@doktorId", doktorId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RandevuDetay
                        {
                            Id = reader.GetInt32(0),
                            HastaId = reader.GetInt32(1),
                            DoktorId = reader.GetInt32(2),
                            HastaTamAd = reader.GetString(3),
                            HastaTc = reader.GetString(4),
                            HastaneAd = reader.GetString(5),
                            PoliklinikAd = reader.GetString(6),
                            RandevuTarihi = reader.GetDateTime(7),
                            RandevuSaati = reader.GetString(8),
                            Durum = reader.GetString(9),
                            Notlar = reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                            OlusturmaTarihi = reader.GetDateTime(11)
                        });
                    }
                }
            }
            return list;
        }

        public void RandevuIptalEt(int randevuId, int hastaId)
        {
            const string sql = @"
                UPDATE dbo.Randevular
                SET Durum = N'Iptal'
                WHERE Id = @id AND HastaId = @hastaId AND Durum = N'Aktif'";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.Parameters.AddWithValue("@hastaId", hastaId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DoktorRandevuTamamla(int randevuId, int doktorId)
        {
            const string sql = @"
                UPDATE dbo.Randevular
                SET Durum = N'Tamamlandi'
                WHERE Id = @id AND DoktorId = @doktorId AND Durum = N'Aktif'";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.Parameters.AddWithValue("@doktorId", doktorId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void SeedProvincesClinicsAndDoctors(SqlConnection conn)
        {
            const string insertHospSql = @"
                IF NOT EXISTS (SELECT 1 FROM dbo.Hastaneler WHERE Il = @il)
                BEGIN
                    INSERT INTO dbo.Hastaneler (Il, Ilce, Ad)
                    VALUES (@il, N'Merkez', @ad);
                END";

            foreach (string il in MhrsSeedData.Iller81)
            {
                using (var cmd = new SqlCommand(insertHospSql, conn))
                {
                    cmd.Parameters.AddWithValue("@il", il);
                    cmd.Parameters.AddWithValue("@ad", $"DEMİRMED {il} Hastanesi");
                    cmd.ExecuteNonQuery();
                }
            }

            const string insertClinicSql = @"
                IF NOT EXISTS (SELECT 1 FROM dbo.Poliklinikler WHERE Ad = @ad)
                BEGIN
                    INSERT INTO dbo.Poliklinikler (Ad) VALUES (@ad);
                END";

            foreach (string pol in MhrsSeedData.MhrsPoliklinikleri)
            {
                using (var cmd = new SqlCommand(insertClinicSql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", pol);
                    cmd.ExecuteNonQuery();
                }
            }

            // Her hastane + poliklinik kombinasyonu icin en az 1 aktif hekim olustur
            const string seedDoctorsSql = @"
                INSERT INTO dbo.Doktorlar (HastaneId, PoliklinikId, Unvan, AdSoyad, Aktif)
                SELECT h.Id, p.Id,
                    CASE ((h.Id + p.Id) % 4)
                        WHEN 0 THEN N'Prof. Dr.'
                        WHEN 1 THEN N'Doç. Dr.'
                        WHEN 2 THEN N'Op. Dr.'
                        ELSE N'Uzm. Dr.'
                    END,
                    CASE ((h.Id * 7 + p.Id * 3) % 10)
                        WHEN 0 THEN N'Ali Aslan'
                        WHEN 1 THEN N'Ayşe Yılmaz'
                        WHEN 2 THEN N'Kemal Demir'
                        WHEN 3 THEN N'Zeynep Arslan'
                        WHEN 4 THEN N'Burak Çelik'
                        WHEN 5 THEN N'Canan Aydın'
                        WHEN 6 THEN N'Selin Yıldız'
                        WHEN 7 THEN N'Murat Aksoy'
                        WHEN 8 THEN N'Elif Koç'
                        ELSE N'Hakan Özkan'
                    END,
                    1
                FROM dbo.Hastaneler h
                CROSS JOIN dbo.Poliklinikler p
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.Doktorlar d
                    WHERE d.HastaneId = h.Id AND d.PoliklinikId = p.Id
                );";

            using (var cmd = new SqlCommand(seedDoctorsSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
