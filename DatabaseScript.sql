-- SinemaDB Veritabanı Oluşturma Scripti
-- SQL Server Management Studio'da bu scripti çalıştırın

-- Veritabanı oluştur
CREATE DATABASE SinemaDB;
GO

USE SinemaDB;
GO

-- Kullanıcılar tablosu (Giriş için)
CREATE TABLE Kullanicilar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    KullaniciAdi NVARCHAR(50) NOT NULL,
    Sifre NVARCHAR(100) NOT NULL,
    KayitTarihi DATETIME DEFAULT GETDATE()
);

-- Varsayılan admin kullanıcısı ekle
INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1907');

-- Yönetmenler tablosu
CREATE TABLE Yonetmenler (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(100) NOT NULL,
    Soyad NVARCHAR(100) NOT NULL,
    DogumTarihi DATE,
    Cinsiyet NVARCHAR(10),
    Biyografi NVARCHAR(500),
    ResimYolu NVARCHAR(500),
    KayitTarihi DATETIME DEFAULT GETDATE()
);

-- Oyuncular tablosu
CREATE TABLE Oyuncular (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(100) NOT NULL,
    Soyad NVARCHAR(100) NOT NULL,
    DogumTarihi DATE,
    Cinsiyet NVARCHAR(10),
    Biyografi NVARCHAR(500),
    ResimYolu NVARCHAR(500),
    KayitTarihi DATETIME DEFAULT GETDATE()
);

-- Salonlar tablosu
CREATE TABLE Salonlar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SalonAdi NVARCHAR(100) NOT NULL,
    Kapasite INT NOT NULL,
    KayitTarihi DATETIME DEFAULT GETDATE()
);

-- Filmler tablosu
CREATE TABLE Filmler (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FilmAdi NVARCHAR(200) NOT NULL,
    YonetmenId INT NULL,
    Tur NVARCHAR(200),
    Sure INT,
    Aciklama NVARCHAR(1000),
    AfisYolu NVARCHAR(500),
    KayitTarihi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (YonetmenId) REFERENCES Yonetmenler(Id)
);

-- Seanslar tablosu (Salon Atama)
CREATE TABLE Seanslar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FilmId INT,
    SalonId INT,
    Tarih DATE,
    Saat TIME,
    KayitTarihi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (FilmId) REFERENCES Filmler(Id),
    FOREIGN KEY (SalonId) REFERENCES Salonlar(Id)
);

-- Biletler tablosu
CREATE TABLE Biletler (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BiletNo NVARCHAR(50) NOT NULL,
    SeansId INT NULL,
    KoltukNo NVARCHAR(10),
    MusteriAd NVARCHAR(100),
    Fiyat DECIMAL(10,2),
    SatisTarihi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (SeansId) REFERENCES Seanslar(Id)
);

PRINT 'Veritabanı ve tablolar başarıyla oluşturuldu!';
GO
