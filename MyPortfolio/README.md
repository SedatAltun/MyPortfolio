# MyPortfolio

Bu proje, ASP.NET Core MVC (.NET 6) ve Entity Framework Core kullanılarak geliştirilmiş dinamik bir portfolyo projesidir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- .NET 6
- Entity Framework Core
- MSSQL
- HTML
- CSS
- JavaScript

## Proje Özellikleri

- Dinamik portfolyo sayfası
- Admin paneli
- Hakkımda alanı yönetimi
- Yetenek ekleme, silme, güncelleme
- Proje ekleme, silme, güncelleme
- Kategori yönetimi
- İletişim formu
- Gelen mesajları admin panelinden görüntüleme

## Admin Giriş Bilgileri

- Kullanıcı Adı: admin
- Şifre: 123456

## Kurulum

1. Projeyi Visual Studio ile aç
2. `appsettings.json` dosyasına MSSQL bağlantını ekle
3. Package Manager Console aç
4. Şu komutları çalıştır:

```powershell
Add-Migration InitialCreate
Update-Database
