/* UYGULAMAx - kurulum script'i. SSMS 22 ile açıp Execute (F5) ile çalıştırın.
   Tablo yapısı uygulamanın Entity Framework modelinden (Model1.edmx) alınmıştır; örnek veriler temsilidir. */
IF DB_ID(N'UYGULAMAx') IS NULL CREATE DATABASE [UYGULAMAx];
GO
USE [UYGULAMAx];
GO
CREATE TABLE [dbo].[BOLUM] (
    [Sira] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [BolumAdi] nvarchar(250) NULL
);
GO
CREATE TABLE [dbo].[PERSONEL] (
    [Sira] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ad] nvarchar(250) NULL,
    [Soyad] nvarchar(250) NULL,
    [TCKimlik] nchar(11) NULL,
    [Bolum] int NULL FOREIGN KEY REFERENCES [dbo].[BOLUM]([Sira])
);
GO
INSERT INTO [dbo].[BOLUM] ([BolumAdi]) VALUES (N'Bilgisayar Programcılığı'), (N'Muhasebe'), (N'Tapu Kadastro');
INSERT INTO [dbo].[PERSONEL] ([Ad], [Soyad], [TCKimlik], [Bolum]) VALUES
 (N'Ali', N'Yılmaz', '10000000001', 1), (N'Ayşe', N'Kaya', '10000000002', 2), (N'Mehmet', N'Demir', '10000000003', 3);
GO
-- Uygulamadaki LINQ sorgusunun stored procedure karşılığı (modelde tanımlı olan dgvPersonel_Doldur)
CREATE PROCEDURE [dbo].[dgvPersonel_Doldur]
    @r float = NULL
AS BEGIN
    SET NOCOUNT ON
    SELECT p.Ad, p.Soyad, p.TCKimlik, b.BolumAdi
    FROM PERSONEL p INNER JOIN BOLUM b ON p.Bolum = b.Sira
END
GO
