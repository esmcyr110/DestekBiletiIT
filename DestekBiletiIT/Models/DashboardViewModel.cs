using System.Collections.Generic;

namespace DestekBiletiIT.Models
{
    public class DashboardViewModel
    {
        public bool IsAdmin { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;

        public int ToplamTalepSayisi { get; set; }
        public int AcikTalepSayisi { get; set; }
        public int IslemdekiTalepSayisi { get; set; }
        public int KapaliTalepSayisi { get; set; }
        public int ToplamKullaniciSayisi { get; set; }

        public List<Bilet> SonTalepler { get; set; } = new List<Bilet>();
    }
}
