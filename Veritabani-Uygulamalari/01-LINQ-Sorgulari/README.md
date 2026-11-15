# LINQ Sorguları

Öğrenci ve kulüp tabloları üzerinde Entity Framework ile çok sayıda LINQ sorgusu: sayma, filtreleme, sıralama, ilk/son kayıtlar.

## Öğrendiklerim

- Query syntax (`from x in ... select x`) ve method syntax (`Where`, `OrderBy`)
- `Count`, `Take`, `Skip`, `OrderByDescending`
- `StartsWith` / `EndsWith` / `Contains` ile metin filtreleme
- Sonuçları DataGridView'e bağlama

## Çalıştırma

1. **Veritabanı (SSMS 22):** `Veri Tabanı` klasöründeki script'i SQL Server Management Studio'da açıp **Execute (F5)**'e basın. Bağlantı cümlesi `data source=.\SQLEXPRESS` kullanır.
2. **Visual Studio:** `WindowsFormsApp1.sln` dosyasını açın, NuGet paketleri otomatik yüklenir ve **F5** ile çalıştırın.
