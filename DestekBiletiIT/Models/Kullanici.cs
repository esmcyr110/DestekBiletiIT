using System.ComponentModel.DataAnnotations;

namespace DestekBiletiIT.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Sifre { get; set; } = string.Empty;

        public int RolId { get; set; }

        public string Rol { get; set; } = "Kullanici";

        public bool SilindiMi { get; set; } = false;
    }
}
