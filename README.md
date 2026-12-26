# MİDBLOGGAPP

ASP.NET Core 8 ve Entity Framework Core ile katmanlı mimaride geliştirilen blog uygulaması.

## Özellikler

- Kayıt, giriş, profil ve parola değiştirme (ASP.NET Core Identity)
- Yazı ekleme, düzenleme, silme, arama ve kategoriye göre listeleme
- Yorum, yoruma yanıt ve beğeni
- Yönetim alanı: özet ekranı, kategoriler, kullanıcılar ve roller
- Resim yüklemede tür ve boyut denetimi, hatalı girişlerde hesap kilitleme

## Kurulum

1. .NET 8 SDK ve PostgreSQL kurun.
2. `M_ID_Blog.Web/appsettings.Local.example.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayın.
   Veritabanı parolasını ve ilk yöneticinin e-postasıyla parolasını yazın. Bu dosya git'e eklenmez.
3. Çalıştırın:

```bash
dotnet run --project M_ID_Blog.Web
```

Veritabanı, roller ve yönetici hesabı ilk çalıştırmada oluşur. `SeedDemoData` değeri `true` ise üç örnek yazı da eklenir.

Tablolar şu an doğrudan modelden oluşturulur. Modeli sonradan değiştirecekseniz önce migration ekleyin;
uygulama migration bulduğunda açılışta onu uygular:

```bash
dotnet ef migrations add IlkSurum --project M_ID_Blog.DataAccess --startup-project M_ID_Blog.Web
```

## Testler

Testler gerçek bir PostgreSQL üzerinde uçtan uca çalışır. Bağlantı bilgisi `BLOG_TEST_DB` ortam değişkeninden okunur;
bu veritabanı her çalıştırmada silinip yeniden oluşturulur.

```bash
dotnet test M_ID_Blog.sln
```

GitHub Actions her gönderimde projeyi derler ve testleri çalıştırır.

## Yapı

| Klasör | Görev |
|---|---|
| `M_ID_Blog.Entities` | Varlık sınıfları |
| `M_ID_Blog.Core` | Ortak arayüzler ve temel sınıflar |
| `M_ID_Blog.DataAccess` | EF Core, repository ve Unit of Work |
| `M_ID_Blog.Business` | İş kuralları, servisler, AutoMapper |
| `M_ID_Blog.Web` | ASP.NET Core MVC, Identity, yönetim alanı |
| `tests` | Uçtan uca testler |
| `src`, `WebApplication1` | Eski denemeler; uygulamanın parçası değildir |

## İletişim

Muhammet İslam Demir · [LinkedIn](https://www.linkedin.com/in/mislamdemir44/) · [GitHub](https://github.com/Mislamdemir44)
