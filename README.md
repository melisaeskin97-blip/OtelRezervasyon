<<<<<<< HEAD
# 🏨 Otel Rezervasyon Sistemi

ASP.NET Core MVC kullanılarak geliştirilmiş web tabanlı otel rezervasyon uygulamasıdır. Sistem, otel rezervasyonlarının yönetilmesini, kayıtların filtrelenmesini ve silinen rezervasyonların geri yüklenmesini sağlar.

## 🚀 Kullanılan Teknolojiler

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server LocalDB
- HTML
- CSS
- Bootstrap
- JavaScript
- Git ve GitHub

## ✨ Proje Özellikleri

- Yönetici ve kullanıcı girişi
- Rezervasyon oluşturma
- Rezervasyonları listeleme
- Rezervasyon güncelleme
- Rezervasyon silme (Soft Delete)
- Silinen rezervasyonları ayrı sayfada görüntüleme
- Silinen rezervasyonları geri yükleme
- Tarih çakışması kontrolü
- Rezervasyon arama ve filtreleme
- Rezervasyon bilgilerini yönetme
- Responsive tasarım

## 🗑️ Soft Delete Özelliği

Projede fiziksel silme yerine Soft Delete yöntemi kullanılmıştır.

Silinen rezervasyonlar veritabanından tamamen kaldırılmaz. Bunun yerine:

- `IsDeleted` alanı `true` yapılır.
- `DeletedAt` alanına silinme tarihi kaydedilir.
- Silinen kayıtlar normal rezervasyon listesinde gösterilmez.
- Yönetici, silinen kayıtları ayrı sayfada görüntüleyebilir.
- Silinen kayıtlar tekrar aktif hale getirilebilir.

## ⚙️ Kurulum

1. Projeyi bilgisayarınıza indirin veya klonlayın.
2. Visual Studio ile çözüm dosyasını açın.
3. `appsettings.json` içerisindeki veritabanı bağlantısını kontrol edin.
4. Package Manager Console üzerinden veritabanı güncellemesini gerçekleştirin:

```powershell
Update-Database
```

5. Projeyi çalıştırın.

## 🔐 Test Kullanıcıları

| Kullanıcı | Kullanıcı Adı | Şifre |
|---|---|---|
| Yönetici | admin | 1234 |
| Kullanıcı | user | 1234 |

## 👩‍💻 Geliştirici

Otel Rezervasyon Sistemi Projesi
=======
\# Otel Rezervasyon Sistemi



ASP.NET Core MVC kullanılarak geliştirilmiş web tabanlı otel rezervasyon yönetim sistemidir.



\## Kullanılan Teknolojiler

\- C#

\- ASP.NET Core MVC

\- Entity Framework Core

\- SQL Server LocalDB

\- HTML, CSS, Bootstrap

\- Git ve GitHub



\## Proje Özellikleri

\- Admin ve kullanıcı giriş sistemi

\- Rezervasyon ekleme, listeleme ve düzenleme

\- Rezervasyon silme (Soft Delete)

\- Silinen rezervasyonları listeleme

\- Silinen rezervasyonları geri yükleme

\- Tarih çakışması kontrolü

\- Rezervasyon arama ve filtreleme



\## Soft Delete

Silinen rezervasyonlar veritabanından tamamen kaldırılmaz. IsDeleted alanı ile silinme durumu, DeletedAt alanı ile silinme tarihi tutulur. Silinen kayıtlar ayrı sayfada görüntülenebilir ve geri yüklenebilir.



\## Kurulum

1\. Projeyi Visual Studio ile açın.

2\. Veritabanı bağlantı ayarlarını yapılandırın.

3\. Package Manager Console üzerinden `Update-Database` komutunu çalıştırın.

4\. Projeyi başlatın.



\## Geliştirici

Melisa Eskin

>>>>>>> c2a771d (README eklendi)
