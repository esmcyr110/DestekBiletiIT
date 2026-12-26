# DestekBiletiIT - IT Destek & Bilet Yönetim Sistemi

<img width="1356" height="745" alt="image" src="https://github.com/user-attachments/assets/e46eb842-5ade-4b30-8b51-0e5f01f2378a" />

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiş; rol bazlı yetkilendirme, dinamik filtreleme, Soft Delete (arşivleme) ve geri yükleme özelliklerine sahip IT Helpdesk & Destek Yönetim uygulamasıdır.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core
- **Veritabanı:** Microsoft SQL Server (SSMS)
- **Frontend:** Bootstrap 5, Bootstrap Icons, Razor Views
- **Kimlik Doğrulama:** Cookie Authentication (Rol Bazlı: Admin / Kullanıcı)

## Temel Özellikler
- **Karşılama Ekranı (Dashboard):** Canlı veritabanı istatistikleri (Toplam, Açık, İşlemde, Kapalı talep sayıları) ve son 5 kayıt özeti.
- **Dinamik Filtreleme (`IQueryable`):** Metin araması, durum filtresi ve tarih aralığı ile çoklu kriterde filtreleme; seçili değerlerin `method="get"` ile korunması ve boş durum (empty state) uyarısı.
- **Soft Delete ve Çöp Kutusu (Arşiv):** Kullanıcılar ve destek talepleri fiziksel olarak silinmez (`SilindiMi = true`). Adminler **Çöp Kutusu** panelinden silinen kayıtları görüntüleyip geri yükleyebilir.
- **Rol Bazlı Yetkilendirme:** Admin ve standart kullanıcı yetkilerinin ayrıştırılması.


