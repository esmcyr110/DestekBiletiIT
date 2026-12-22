namespace DestekBiletiIT.Models;

public class BiletKategori
{
    public int BiletId { get; set; }
    public Bilet Bilet { get; set; } = null!;

    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;
}