using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DestekBiletiIT.Models
{
    public class Durum
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Durum adı zorunludur.")]
        public string Ad { get; set; } = string.Empty;

        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
    }
}