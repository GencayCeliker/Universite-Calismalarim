/* DbAdahan - kurulum script'i. SSMS 22 ile açıp Execute (F5) ile çalıştırın.
   Tablo yapısı uygulamanın Entity Framework modelinden (Model1.edmx) alınmıştır; örnek veriler temsilidir. */
IF DB_ID(N'DbAdahan') IS NULL CREATE DATABASE [DbAdahan];
GO
USE [DbAdahan];
GO
CREATE TABLE [dbo].[TBLKITAP] (
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [KTAPADI] nvarchar(50) NULL,
    [YAZAR] nvarchar(50) NULL,
    [TURU] nvarchar(50) NULL
);
GO
INSERT INTO [dbo].[TBLKITAP] ([KTAPADI], [YAZAR], [TURU]) VALUES
 (N'Kürk Mantolu Madonna', N'Sabahattin Ali', N'Roman'),
 (N'Sefiller', N'Victor Hugo', N'Roman'),
 (N'Nutuk', N'Mustafa Kemal Atatürk', N'Tarih'),
 (N'Simyacı', N'Paulo Coelho', N'Roman');
GO
