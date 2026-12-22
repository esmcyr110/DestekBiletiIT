using System;

namespace DestekBiletiIT.Models
{
    public class DestekBileti
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;

        // "Beklemede", "Inceleniyor", "Tamamlandi", "Reddedildi"
        public string Durum { get; set; } = "Beklemede";

        // İsteği açan kullanıcının adı
        public string OlusturanKullanici { get; set; } = string.Empty;

        // Admin kontrol ederken yazdığı yanıt veya inceleme notu
        public string? AdminNotu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}