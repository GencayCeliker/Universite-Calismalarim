/* DBUOGTS veritabanı - SQL Server'dan dışa aktarıldı (2026-11-15)
   SSMS ile açıp Execute (F5) ile çalıştırın. */
IF DB_ID(N'DBUOGTS') IS NULL CREATE DATABASE [DBUOGTS];
GO
USE [DBUOGTS];
GO

CREATE TABLE [dbo].[TBLDEVAMSİZLİK] (
    [DevamsizlikId] int IDENTITY(1,1) NOT NULL,
    [Tarih] date NULL,
    [Durum] bit NULL,
    [Aciklama] nvarchar(50) NULL,
    [OgrenciId] int NULL,
    CONSTRAINT [PK_TBLDEVAMSİZLİK] PRIMARY KEY ([DevamsizlikId])
);
GO

CREATE TABLE [dbo].[TBLOGRENCI] (
    [OgrenciId] int IDENTITY(1,1) NOT NULL,
    [AdSoyad] nvarchar(50) NULL,
    [Numara] nchar(10) NULL,
    [Sinif] nchar(10) NULL,
    [Durum] bit NULL DEFAULT ((1)),
    CONSTRAINT [PK_TBLOGRENCI] PRIMARY KEY ([OgrenciId])
);
GO

SET IDENTITY_INSERT [dbo].[TBLDEVAMSİZLİK] ON;
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (1, '2025-12-15', 1, N'geldi', 1);
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (2, '2025-12-10', 0, N'gelmedi', 2);
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (3, '2025-12-17', 1, N'geldi', 3);
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (4, '2025-12-14', 0, N'gelmedi', 4);
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (5, '2025-12-13', 0, N'gelmedi', 5);
INSERT INTO [dbo].[TBLDEVAMSİZLİK] ([DevamsizlikId], [Tarih], [Durum], [Aciklama], [OgrenciId]) VALUES (6, '2025-12-12', 1, N'geldi', 2);
SET IDENTITY_INSERT [dbo].[TBLDEVAMSİZLİK] OFF;
GO

SET IDENTITY_INSERT [dbo].[TBLOGRENCI] ON;
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (1, N'Ahmet Ün', N'2052090561', N'1         ', 1);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (2, N'Hüseyin Yüce ', N'2052090568', N'2         ', 1);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (3, N'Görkem Geldim', N'2052090560', N'1         ', 1);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (4, N'Ahmet Efe', N'2052090520', N'2         ', 1);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (5, N'Merve Alptekin', N'2052090522', N'2         ', 0);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (6, N'Emrah Çapkan', N'205209072 ', N'1         ', 0);
INSERT INTO [dbo].[TBLOGRENCI] ([OgrenciId], [AdSoyad], [Numara], [Sinif], [Durum]) VALUES (7, N'Ahmet', N'205209    ', N'12        ', 0);
SET IDENTITY_INSERT [dbo].[TBLOGRENCI] OFF;
GO

ALTER TABLE [dbo].[TBLDEVAMSİZLİK] ADD CONSTRAINT [FK_TBLDEVAMSİZLİK_TBLOGRENCI] FOREIGN KEY ([OgrenciId]) REFERENCES [dbo].[TBLOGRENCI] ([OgrenciId]);
GO
