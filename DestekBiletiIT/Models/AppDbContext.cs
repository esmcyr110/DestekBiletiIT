using Microsoft.EntityFrameworkCore;

namespace DestekBiletiIT.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Durum> Durumlar => Set<Durum>();
        public DbSet<Bilet> Biletler => Set<Bilet>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Varsayılan Bilet Durumları
            modelBuilder.Entity<Durum>().HasData(
                new Durum { Id = 1, Ad = "Açık" },
                new Durum { Id = 2, Ad = "İnceleniyor" },
                new Durum { Id = 3, Ad = "Kapalı" }
            );

            // Başlangıç Admin ve Kullanıcı Hesapları
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici
                {
                    Id = 1,
                    KullaniciAdi = "admin",
                    Sifre = "1234",
                    Rol = "Admin"
                },
                new Kullanici
                {
                    Id = 2,
                    KullaniciAdi = "kullanici",
                    Sifre = "1234",
                    Rol = "Kullanici"
                }
            );
        }
    }
}