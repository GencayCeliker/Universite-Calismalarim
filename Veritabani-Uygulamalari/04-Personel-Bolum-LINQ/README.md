# Personel–Bölüm Listesi (LINQ Join)

Personel ve bölüm tablolarını LINQ `join` ile birleştirip ad, soyad, TC Kimlik ve bölüm adını listeleyen uygulama. Veri Tabanı 1 dersinin ilk Entity Framework uygulamasıdır.

## Öğrendiklerim

- İki tabloyu LINQ ile birleştirme (`join ... on ... equals`)
- Anonim tip ile sadece gereken sütunları seçme (`select new { ... }`)
- Aynı sonucun stored procedure karşılığı (`dgvPersonel_Doldur`): kodda yorum satırı olarak alternatif gösterilir, script'te prosedür hazırdır

## Çalıştırma

1. **Veritabanı (SSMS 22):** `Veri Tabanı/UYGULAMAx.sql` dosyasını açıp **Execute (F5)**'e basın. Bağlantı cümlesi `data source=.\SQLEXPRESS` kullanır.
2. **Visual Studio:** `uygulamax.sln` dosyasını açın, NuGet paketleri otomatik yüklenir; **F5** ile çalıştırın.
