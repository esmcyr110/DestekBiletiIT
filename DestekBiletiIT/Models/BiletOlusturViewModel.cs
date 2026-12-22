using System.ComponentModel.DataAnnotations;

namespace DestekBiletiIT.Models
{
    public class BiletOlusturViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Aciklama { get; set; } = string.Empty;

        public int? DurumId { get; set; }
    }
}