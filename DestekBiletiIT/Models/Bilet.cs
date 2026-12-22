using System;
using System.ComponentModel.DataAnnotations;

namespace DestekBiletiIT.Models
{
    public class Bilet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Aciklama { get; set; } = string.Empty;

        public int? DurumId { get; set; }
        public Durum? Durum { get; set; }

        public string? Karar { get; set; }
        public string? RedAciklamasi { get; set; }
        public string? AdminCevabi { get; set; }
        public DateTime? CevapTarihi { get; set; }
        public string? BelgeYolu { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool SilindiMi { get; set; } = false;
    }
}
