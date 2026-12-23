# Araç Servis Yönetim Sistemi (ASP.NET Core MVC)

Üyelerin servis talebi açabildiği; yöneticilerin iş emirlerini yönetebildiği, dekont yükleyebildiği, Excel uyumlu rapor indirebildiği, kullanıcı/rol yönetimi yapabildiği ve Soft Delete (Çöp Kutusu + Geri Yükleme) destekleyen uygulama.

## Kullanılan Teknolojiler
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap

## Çalıştırma Adımları
1. `appsettings.json` içindeki bağlantı dizesini (şifre/hassas bilgi olmadan) kendi SQL Server ortamınıza göre güncelleyin.
2. Package Manager Console veya terminalde `Update-Database` / `dotnet ef database update` komutunu çalıştırın.
3. Uygulamayı `dotnet run` veya Visual Studio üzerinden başlatın.