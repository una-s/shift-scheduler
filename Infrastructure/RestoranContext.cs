using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class RestoranContext : IdentityDbContext<Nalog, IdentityRole<int>, int>
{
    public DbSet<Restoran> Restorani { get; set; }
    public DbSet<Zaposleni> Zaposleni { get; set; }
    public DbSet<Radnik> Radnici { get; set; }
    public DbSet<MenadzerSmene> MenadzeriSmene { get; set; }
    public DbSet<Stanica> Stanice { get; set; }
    public DbSet<Obuka> Obuke { get; set; }
    public DbSet<Smena> Smene { get; set; }
    public DbSet<Dodela> Dodele { get; set; }
    public DbSet<Potreba> Potrebe { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=RasporedSmena; Integrated Security=True;")
               .LogTo(Console.WriteLine);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // Identity tabele

        modelBuilder.Entity<Restoran>(e =>
        {
            e.ToTable("Restoran");
            e.HasKey(r => r.IdRestoran);
            e.Property(r => r.Naziv).HasMaxLength(100);
            e.Property(r => r.Adresa).HasMaxLength(200);
        });

        // nasleđivanje: TPT (posebna tabela za svaku podklasu)
        modelBuilder.Entity<Zaposleni>(e =>
        {
            e.UseTptMappingStrategy();
            e.ToTable("Zaposleni");
            e.HasKey(z => z.IdZaposleni);
            e.Property(z => z.Ime).HasMaxLength(50);
            e.Property(z => z.Prezime).HasMaxLength(50);
            e.Property(z => z.Vrsta).HasConversion<string>().HasMaxLength(20);
            e.HasOne(z => z.Restoran).WithMany(r => r.Zaposleni)
             .HasForeignKey(z => z.IdRestoran).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Radnik>().ToTable("Radnik")
            .Property(r => r.Zvanje).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<MenadzerSmene>().ToTable("MenadzerSmene");

        modelBuilder.Entity<Nalog>(e =>
        {
            e.ToTable("Nalog");
            e.Property(n => n.Id).HasColumnName("IdNalog");
            e.HasOne(n => n.Zaposleni).WithOne(z => z.Nalog)
             .HasForeignKey<Nalog>(n => n.IdZaposleni).OnDelete(DeleteBehavior.Restrict);
        });

        // slab objekat: složeni ključ
        modelBuilder.Entity<Stanica>(e =>
        {
            e.ToTable("Stanica");
            e.HasKey(s => new { s.IdRestoran, s.IdStanica });
            e.Property(s => s.IdStanica).ValueGeneratedOnAdd();
            e.Property(s => s.Naziv).HasMaxLength(50);
            e.HasOne(s => s.Restoran).WithMany(r => r.Stanice)
             .HasForeignKey(s => s.IdRestoran).OnDelete(DeleteBehavior.Restrict);
        });

        // M:N sa dodatnim podatkom
        modelBuilder.Entity<Obuka>(e =>
        {
            e.ToTable("Obuka");
            e.HasKey(o => new { o.IdZaposleni, o.IdRestoran, o.IdStanica });
            e.HasOne(o => o.Zaposleni).WithMany(z => z.Obuke)
             .HasForeignKey(o => o.IdZaposleni).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Stanica).WithMany()
             .HasForeignKey(o => new { o.IdRestoran, o.IdStanica }).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Smena>(e =>
        {
            e.ToTable("Smena", t => t.HasCheckConstraint("CK_Smena_Vreme", "[Kraj] > [Pocetak]"));
            e.HasKey(s => s.IdSmena);
            e.HasAlternateKey(s => new { s.IdSmena, s.IdRestoran });
            e.HasOne(s => s.Restoran).WithMany(r => r.Smene)
             .HasForeignKey(s => s.IdRestoran).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Dodela>(e =>
        {
            e.ToTable("Dodela");
            e.HasKey(d => new { d.IdSmena, d.IdZaposleni });
            // smena i stanica moraju biti iz istog restorana
            e.HasOne(d => d.Smena).WithMany(s => s.Dodele)
             .HasForeignKey(d => new { d.IdSmena, d.IdRestoran })
             .HasPrincipalKey(s => new { s.IdSmena, s.IdRestoran })
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Zaposleni).WithMany(z => z.Dodele)
             .HasForeignKey(d => d.IdZaposleni).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Stanica).WithMany()
             .HasForeignKey(d => new { d.IdRestoran, d.IdStanica }).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Potreba>(e =>
        {
            e.ToTable("Potreba", t =>
            {
                t.HasCheckConstraint("CK_Potreba_Vreme", "[Kraj] > [Pocetak]");
                t.HasCheckConstraint("CK_Potreba_Broj", "[PotrebanBroj] > 0");
            });
            e.HasKey(p => p.IdPotreba);
            e.Property(p => p.DanUNedelji).HasConversion<string>().HasMaxLength(15);
            e.HasOne(p => p.Stanica).WithMany()
             .HasForeignKey(p => new { p.IdRestoran, p.IdStanica }).OnDelete(DeleteBehavior.Restrict);
        });
    }
}