# PilatesStudio

Bir pilates salonunun ders programını, hocalarını ve üyelerini yönetmek için geliştirilen web uygulaması.

> 🚧 Proje geliştirme aşamasındadır. Güncel durum için [yol haritasına](#yol-haritası) bakabilirsiniz.

## Hedeflenen Özellikler

- Haftalık ders programını görüntüleme ve yönetme
- 1, 2 ve 4 kişilik dersler (Reformer, Mat, Yoga vb.)
- Hocaları yetkinliklerine göre derslerle eşleştirme
- Üyelerin hangi ders türlerine katıldığını takip etme
- Yönetici ve hoca rolleri

## İş Kuralları

- Dersler yalnızca hafta içi, 09:00–22:00 arasında yapılır.
- Her ders 1 saat sürer.
- Bir hoca günde en fazla 8 saat ders verebilir.
- Hoca yalnızca yetkin olduğu ders türüne atanabilir.
- Bir hocaya veya üyeye aynı saatte iki ders verilemez.
- Ders kapasitesi aşılamaz.

## Teknolojiler (planlanan)

| Katman | Teknoloji |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Veri erişimi | Entity Framework Core |
| Kimlik doğrulama | JWT |
| Frontend | React + TypeScript |
| DevOps | Docker, GitHub Actions |

## Mimari

Proje, Clean Architecture yaklaşımıyla katmanlara ayrılır:

```
src/
  PilatesStudio.Domain          Varlıklar ve iş kuralları
  PilatesStudio.Application     Kullanım senaryoları ve arayüzler
  PilatesStudio.Infrastructure  Veritabanı ve dış servisler
  PilatesStudio.Api             HTTP endpoint'leri
tests/
  PilatesStudio.Domain.Tests    Birim testleri
```

## Kurulum

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/elifcansu/PilatesStudio.git
cd PilatesStudio
dotnet build
dotnet run --project src/PilatesStudio.Api
```

## Yol Haritası

- [ ] ASP.NET Core Web API
- [ ] EF Core, Code First ve migration'lar
- [ ] Clean Architecture, SOLID ve birim testleri
- [ ] JWT ile kimlik doğrulama ve yetkilendirme
- [ ] React arayüzü
- [ ] Docker ve CI/CD
