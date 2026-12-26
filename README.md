# MİDBLOGGAPP

ASP.NET Core ve Entity Framework Core ile katmanlı mimaride geliştirilen blog uygulaması.

**Durum: geliştirme aşamasında.** Veri, iş ve controller katmanları yazıldı; `M_ID_Blog.Web` için Razor sayfaları (Views) henüz eklenmedi.

## Yapı

| Klasör | Görev |
|---|---|
| `M_ID_Blog.Entities` | Varlık sınıfları |
| `M_ID_Blog.Core` | Ortak arayüzler ve temel sınıflar |
| `M_ID_Blog.DataAccess` | EF Core, repository ve Unit of Work |
| `M_ID_Blog.Business` | İş kuralları, servisler, AutoMapper |
| `M_ID_Blog.Web` | ASP.NET Core MVC, Identity, yönetim alanı |
| `src` | React + TypeScript arayüz denemesi |
| `WebApplication1` | İlk MVC denemesi |

## Teknolojiler

.NET 7, ASP.NET Core Identity, Entity Framework Core, PostgreSQL, React, TypeScript, Tailwind CSS

## Kurulum

1. .NET 7 SDK ve PostgreSQL kurun.
2. `M_ID_Blog.Web/appsettings.Local.example.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayın;
   veritabanı ve ilk yönetici parolasını yazın. Bu dosya git'e eklenmez.
3. Migration oluşturup veritabanına uygulayın (`dotnet ef`), sonra çalıştırın:

```bash
dotnet run --project M_ID_Blog.Web
```

## İletişim

Muhammet İslam Demir · [LinkedIn](https://www.linkedin.com/in/mislamdemir44/) · [GitHub](https://github.com/Mislamdemir44)
