using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.Models;

namespace MusteriKayitSistemi.Veri
{
    public class VeritabaniContext : DbContext
    {
        public VeritabaniContext(DbContextOptions<VeritabaniContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
        public DbSet<Seans> Seanslar { get; set; }
        public DbSet<Bilet> Biletler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Odeme> Odemeler { get; set; }
        public DbSet<Salon> Salonlar { get; set; }
        public DbSet<Kampanya> Kampanyalar { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Odeme>()
                .Property(o => o.Tutar)
                .HasColumnType("decimal(18,2)");

            // Etkinlik modelinde BiletFiyati alanı varsa migration uyarısını önlemek için açabilirsin:
            // modelBuilder.Entity<Etkinlik>()
            //     .Property(e => e.BiletFiyati)
            //     .HasColumnType("decimal(18,2)");
        }
    }
}