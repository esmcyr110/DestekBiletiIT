namespace DestekBiletiIT.Models;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;

    public ICollection<BiletKategori> BiletKategoriler { get; set; } = new List<BiletKategori>();
}