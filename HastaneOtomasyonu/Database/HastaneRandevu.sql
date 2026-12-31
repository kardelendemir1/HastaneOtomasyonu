-- MHRS Benzeri Hastane Randevu Sistemi Veritabanı Scripti
-- SQL Server / LocalDB uyumlu

IF DB_ID('HastaneRandevuDB') IS NULL
BEGIN
    CREATE DATABASE HastaneRandevuDB;
END
GO

USE HastaneRandevuDB;
GO

IF OBJECT_ID('dbo.Randevular', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Randevular (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HastaId INT NOT NULL,
        DoktorId INT NOT NULL,
        RandevuTarihi DATE NOT NULL,
        RandevuSaati NVARCHAR(5) NOT NULL, -- Orn: '09:00'
        Durum NVARCHAR(20) NOT NULL DEFAULT N'Aktif', -- Aktif, Iptal, Tamamlandi
        Notlar NVARCHAR(250) NULL,
        OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Doktorlar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doktorlar (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HastaneId INT NOT NULL,
        PoliklinikId INT NOT NULL,
        Unvan NVARCHAR(30) NOT NULL,
        AdSoyad NVARCHAR(100) NOT NULL,
        Aktif BIT NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID('dbo.Poliklinikler', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Poliklinikler (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Ad NVARCHAR(100) NOT NULL UNIQUE
    );
END
GO

IF OBJECT_ID('dbo.Hastaneler', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hastaneler (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Il NVARCHAR(50) NOT NULL,
        Ilce NVARCHAR(50) NOT NULL,
        Ad NVARCHAR(150) NOT NULL
    );
END
GO

IF OBJECT_ID('dbo.Hastalar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hastalar (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TcKimlikNo CHAR(11) NOT NULL UNIQUE,
        Ad NVARCHAR(50) NOT NULL,
        Soyad NVARCHAR(50) NOT NULL,
        DogumTarihi DATE NOT NULL,
        Cinsiyet NVARCHAR(10) NOT NULL,
        Telefon NVARCHAR(20) NULL,
        Eposta NVARCHAR(100) NULL,
        SifreHash NVARCHAR(128) NOT NULL,
        KayitTarihi DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Foreign Keys & Unique Slot Index
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Doktorlar_Hastaneler')
    ALTER TABLE dbo.Doktorlar ADD CONSTRAINT FK_Doktorlar_Hastaneler FOREIGN KEY (HastaneId) REFERENCES dbo.Hastaneler(Id);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Doktorlar_Poliklinikler')
    ALTER TABLE dbo.Doktorlar ADD CONSTRAINT FK_Doktorlar_Poliklinikler FOREIGN KEY (PoliklinikId) REFERENCES dbo.Poliklinikler(Id);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Randevular_Hastalar')
    ALTER TABLE dbo.Randevular ADD CONSTRAINT FK_Randevular_Hastalar FOREIGN KEY (HastaId) REFERENCES dbo.Hastalar(Id);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Randevular_Doktorlar')
    ALTER TABLE dbo.Randevular ADD CONSTRAINT FK_Randevular_Doktorlar FOREIGN KEY (DoktorId) REFERENCES dbo.Doktorlar(Id);
GO

-- Ayni doktor, tarih ve saatte birden fazla aktif randevu olusmasini engelle
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Randevular_AktifSlot')
    CREATE UNIQUE INDEX UX_Randevular_AktifSlot
    ON dbo.Randevular (DoktorId, RandevuTarihi, RandevuSaati)
    WHERE Durum = N'Aktif';
GO

-- Ornek Veriler (Seed Data)
IF NOT EXISTS (SELECT 1 FROM dbo.Hastaneler)
BEGIN
    INSERT INTO dbo.Hastaneler (Il, Ilce, Ad) VALUES
    (N'İstanbul', N'Kadıköy', N'Kadıköy Eğitim ve Araştırma Hastanesi'),
    (N'İstanbul', N'Şişli', N'Şişli Hamidiye Etfal Eğitim ve Araştırma Hastanesi'),
    (N'Ankara', N'Çankaya', N'Ankara Şehir Hastanesi'),
    (N'İzmir', N'Konak', N'İzmir Atatürk Eğitim ve Araştırma Hastanesi');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Poliklinikler)
BEGIN
    INSERT INTO dbo.Poliklinikler (Ad) VALUES
    (N'Dahiliye (İç Hastalıkları)'),
    (N'Kardiyoloji'),
    (N'Göz Hastalıkları'),
    (N'Ortopedi ve Travmatoloji'),
    (N'Kulak Burun Boğaz (KBB)'),
    (N'Dermatoloji (Cildiye)');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Doktorlar)
BEGIN
    INSERT INTO dbo.Doktorlar (HastaneId, PoliklinikId, Unvan, AdSoyad) VALUES
    (1, 1, N'Uzm. Dr.', N'Ayşe Yılmaz'),
    (1, 1, N'Doç. Dr.', N'Mehmet Kaya'),
    (1, 2, N'Prof. Dr.', N'Kemal Demir'),
    (1, 3, N'Op. Dr.', N'Zeynep Arslan'),
    (2, 1, N'Uzm. Dr.', N'Emre Şahin'),
    (2, 4, N'Op. Dr.', N'Burak Çelik'),
    (2, 5, N'Uzm. Dr.', N'Elif Koç'),
    (3, 1, N'Uzm. Dr.', N'Canan Aydın'),
    (3, 2, N'Doç. Dr.', N'Hakan Özkan'),
    (3, 6, N'Uzm. Dr.', N'Selin Yıldız'),
    (4, 3, N'Op. Dr.', N'Murat Aksoy'),
    (4, 5, N'Uzm. Dr.', N'Deniz Polat');
END
GO
