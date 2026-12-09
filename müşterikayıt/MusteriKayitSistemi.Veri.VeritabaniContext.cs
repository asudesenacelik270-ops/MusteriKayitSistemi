public class VeritabaniContext : DbContext
{
    public VeritabaniContext(DbContextOptions<VeritabaniContext> options) : base(options)
    {
    }

    public DbSet<Film> Filmler => Set<Film>();
    public DbSet<Etkinlik> Etkinlikler => Set<Etkinlik>();
    public DbSet<Seans> Seanslar => Set<Seans>();
    public DbSet<Bilet> Biletler => Set<Bilet>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<Salon> Salonlar => Set<Salon>();
    public DbSet<Kampanya> Kampanyalar => Set<Kampanya>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Film>()
            .Property(f => f.Fiyat)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Odeme>()
            .Property(o => o.Tutar)
            .HasColumnType("decimal(18,2)");

        // Etkinlik modelinde BiletFiyati alanı varsa migration uyarısını önlemek için açabilirsin:
        // modelBuilder.Entity<Etkinlik>()
        //     .Property(e => e.BiletFiyati)
        //     .HasColumnType("decimal(18,2)");
    }
}