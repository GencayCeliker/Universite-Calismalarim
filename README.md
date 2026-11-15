# 🎓 Üniversite Çalışmalarım

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2%20%7C%204.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET%20MVC-5-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

**Tokat Gaziosmanpaşa Üniversitesi – Bilgisayar Programcılığı** bölümünde derslerde yazdığım C# konsol uygulamaları ve uygulama sınavı web projesi.

> Java algoritma çalışmalarım ayrı bir depodadır: [Java-Algoritma-Cozumleri](https://github.com/GencayCeliker/Java-Algoritma-Cozumleri)

---

## 📂 İçerik

### 1. `CSharp-Console-Projeleri/` – Döngü ve algoritma alıştırmaları

Her klasör kendi `.sln` dosyasına sahip bağımsız bir konsol uygulamasıdır (.NET Framework 4.8).

| Proje | Ne yapar? |
| --- | --- |
| `console` | Klavyeden girilen 3 sayının ortalamasını hesaplar |
| `ConsoleApplication1` | 20'den 1'e doğru 4'er azalarak sayıları yazar (`for` ile geri sayım) |
| `ConsoleApplication2` | İç içe döngü izleme sorusu: değişkenlerin son değerini bulma (iç döngü hiç çalışmaz, sonuç `1` ve `2`) |
| `ConsoleApplication3` | 1–99 arasında basamakları toplamı tek olan sayıları listeler |
| `ConsoleApplication4` | Klavyeden girilen 10 sayının ortalamasını hesaplar |
| `ConsoleApplication5` | 1'den N'e kadar tek sayıların toplamı ve çarpımı, çift sayıların karelerinin toplamı |
| `ConsoleApplication6` | Ekrana 5 kez "MRB İstanbul" yazar |

### 2. `UygulamaSinaviWeb/` – Uygulama sınavı (ASP.NET MVC 5)

Web Tasarımı dersinin uygulama sınavında hazırlanan tek sayfalık site:

* Bootstrap 5 kartları ile "TASARIMI" / "WEB" kutuları (özel CSS sınıfları ile renklendirme)
* Sıralı liste ile hobiler
* Görsel bağlantılı yemek listesi (zeytinyağlı ve etli yemekler, sırasız listeler)
* Sınav sayfası: `DefaultController` → `Views/Default/Index.cshtml`

Veritabanı kullanmaz.

---

## ⚙️ Kurulum ve Çalıştırma

### Gereksinimler

* **Visual Studio 2022** veya **Visual Studio 2026**
  * Konsol uygulamaları için: *.NET masaüstü geliştirme* iş yükü + **.NET Framework 4.8 hedefleme paketi**
  * Web projesi için: *ASP.NET ve web geliştirme* iş yükü + **.NET Framework 4.7.2 hedefleme paketi**

### Projeyi indirin

```bash
git clone https://github.com/GencayCeliker/Universite-Calismalarim.git
```

### Konsol uygulamaları

1. Çalıştırmak istediğiniz projenin klasöründeki `.sln` dosyasını açın (ör. `CSharp-Console-Projeleri/ConsoleApplication3/ConsoleApplication3.sln`).
2. **F5** (veya hata ayıklamadan çalıştırmak için **Ctrl+F5**) ile başlatın.

### Web projesi

1. `UygulamaSinaviWeb/UygulamaSinaviWeb.sln` dosyasını açın.
2. NuGet paketleri ilk derlemede otomatik geri yüklenir. Yüklenmezse: **Solution Explorer → sağ tık → Restore NuGet Packages**.
3. **F5** ile IIS Express üzerinde başlatın.
4. Sınav sayfasını görmek için tarayıcıda adresin sonuna **`/Default`** ekleyin (ör. `https://localhost:44387/Default`).

> Konsolda Türkçe karakterler bozuk görünürse Windows Terminal kullanın veya konsolda `chcp 65001` çalıştırın.

---

## 📝 Lisans

[MIT](LICENSE)
