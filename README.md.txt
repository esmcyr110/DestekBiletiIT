# IT Destek & Bilet Yönetim Sistemi (DestekBiletiIT)

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiş; rol bazlı yetkilendirme, dinamik filtreleme, Soft Delete (arşivleme) ve geri yükleme özelliklerine sahip IT Helpdesk & Destek Yönetim uygulamasıdır.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core
- **Veritabanı:** Microsoft SQL Server (SSMS)
- **Frontend:** Bootstrap 5, Bootstrap Icons, Razor Views
- **Kimlik Doğrulama:** Cookie Authentication (Rol Bazlı: Admin / Kullanıcı)

## Temel Özellikler
- **Karşılama Ekranı (Dashboard):** Canlı veritabanı istatistikleri (Toplam, Açık, İşlemde, Kapalı talep sayıları) ve son 5 kayıt özeti.
- **Dinamik Filtreleme (`IQueryable`):** Metin araması, durum filtresi ve tarih aralığı ile çoklu kriterde filtreleme; seçili değerlerin `method="get"` ile korunması ve boş durum (empty state) uyarısı.
- **Soft Delete ve Çöp Kutusu (Arşiv):** Kullanıcılar ve destek talepleri fiziksel olarak silinmez (`SilindiMi = true`). Adminler **Çöp Kutusu** panelinden silinen kayıtları görüntüleyip tek tıkla geri yükleyebilir.
- **Raporlama:** Admin kullanıcılar için talepleri Excel ve PDF formatında dışa aktarma.
- **Aktif Menü Vurgusu:** `_Layout.cshtml` üzerinde `ViewContext.RouteData` ile bulunulan sayfanın otomatik vurgulanması.

## Kurulum Adımları
1. Projeyi bilgisayarınıza indirin ve `DestekBiletiIT.sln` dosyasını Visual Studio ile açın.
2. `appsettings.json` dosyasındaki SQL Server bağlantı cümlesini (`ConnectionStrings`) kendi bilgisayarınıza göre güncelleyin.
3. SSMS üzerinde veritabanınızda `Biletler` ve `Kullanicilar` tablolarında `SilindiMi` (`BIT NOT NULL DEFAULT 0`) sütununun bulunduğundan emin olun.
4. Visual Studio'da **`Ctrl + F5`** ile projeyi çalıştırın.
