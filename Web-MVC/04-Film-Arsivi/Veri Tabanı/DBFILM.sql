/* DBFILM veritabanı - SQL Server'dan dışa aktarıldı (2026-11-15)
   SSMS ile açıp Execute (F5) ile çalıştırın. */
IF DB_ID(N'DBFILM') IS NULL CREATE DATABASE [DBFILM];
GO
USE [DBFILM];
GO

CREATE TABLE [dbo].[TBLFILM] (
    [ID] int IDENTITY(1,1) NOT NULL,
    [FilmAdi] nvarchar(max) NULL,
    [Yonetmen] nvarchar(100) NULL,
    [Tur] nvarchar(100) NULL,
    [Sure] int NULL,
    [YayinTarihi] datetime NULL,
    [FragmanLinki] nvarchar(max) NULL,
    [afis] nvarchar(max) NULL,
    CONSTRAINT [PK_TBLFILM] PRIMARY KEY ([ID])
);
GO

SET IDENTITY_INSERT [dbo].[TBLFILM] ON;
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (1, N'Babam ve Oğlum', N'Şükrü Avşar', N'Aksiyon', 90, '2019-12-19 00:00:00.000', N'https://www.youtube.com/watch?v=k0fzRVX_ptM', N'https://upload.wikimedia.org/wikipedia/tr/e/e5/Babam_ve_O%C4%9Flum.jpg');
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (2, N'Tosun Paşa', N'Kartal Tibet', N'Komedi', 120, '2015-12-19 00:00:00.000', N'https://www.youtube.com/watch?v=OxSz6qzM2G4', N'https://upload.wikimedia.org/wikipedia/tr/7/74/Tosun_pasa_film.jpg');
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (3, N'Düğün Dernek', N'Selçuk Aydemir', N'Dram', 120, '2020-12-19 00:00:00.000', N'https://www.youtube.com/watch?v=DjxirzxarNU', N'https://upload.wikimedia.org/wikipedia/tr/e/e7/D%C3%BC%C4%9F%C3%BCn_Dernek_%28film%29_Afi%C5%9Fi.jpg');
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (4, N'Zaman Makinesi 1973', N'Aram Gülyüz', N'Aksiyon', 120, '2014-12-19 00:00:00.000', N'https://www.youtube.com/watch?v=sYIM477Oz8M', N'https://i.ytimg.com/vi/ieIY-zaYbOk/maxresdefault.jpg');
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (6, N'qeqweqw', N'qewqewq', N'qewqe', 90, '2011-10-14 00:00:00.000', N'https://www.youtube.com/watch?v=k0fzRVX_ptM', N'https://upload.wikimedia.org/wikipedia/tr/e/e5/Babam_ve_O%C4%9Flum.jpg');
INSERT INTO [dbo].[TBLFILM] ([ID], [FilmAdi], [Yonetmen], [Tur], [Sure], [YayinTarihi], [FragmanLinki], [afis]) VALUES (7, N'Korku kAPANI', N'qweqwewq', N'aksiyon', 90, NULL, N'https://www.youtube.com/watch?v=k0fzRVX_ptM', N'https://www.ozenfilm.com.tr/s/2375/i/kwai-boo-super-kahramanlar-v2.jpg');
SET IDENTITY_INSERT [dbo].[TBLFILM] OFF;
GO

