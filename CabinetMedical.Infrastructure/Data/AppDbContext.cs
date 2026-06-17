using CabinetMedical.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<RDV> RDVs { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Assurance> Assurances { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<Certificat> Certificats { get; set; }
        public DbSet<APCI> APCIs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.NumPat);
                entity.Property(p => p.NomPat).IsRequired().HasMaxLength(100);
                entity.Property(p => p.PrenPat).IsRequired().HasMaxLength(100);
                entity.Property(p => p.SexPat).HasMaxLength(1);
                entity.Property(p => p.AddrPat).HasMaxLength(200);
                entity.Property(p => p.NumTel).HasMaxLength(20);
            });

            modelBuilder.Entity<RDV>(entity =>
            {
                entity.HasKey(r => r.NumRdv);
                entity.Property(r => r.ValRdv).HasMaxLength(200);
                entity.HasOne(r => r.Patient)
                      .WithMany(p => p.RDVs)
                      .HasForeignKey(r => r.NumPat)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Consultation>(entity =>
            {
                entity.HasKey(c => c.NumCons);
                entity.Property(c => c.DaigCons).HasMaxLength(500);
                entity.HasOne(c => c.Patient)
                      .WithOne(p => p.Consultation)
                      .HasForeignKey<Consultation>(c => c.NumPat)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Assurance>(entity =>
            {
                entity.HasKey(a => a.NumMatPat);
                entity.Property(a => a.TypeCans).IsRequired().HasMaxLength(50);
                entity.HasOne(a => a.Patient)
                      .WithOne(p => p.Assurance)
                      .HasForeignKey<Assurance>(a => a.NumPat)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Ordonnance>(entity =>
            {
                entity.HasKey(o => o.NumOrdnn);
                entity.Property(o => o.NomMedc).HasMaxLength(100);
                entity.Property(o => o.FormMedc).HasMaxLength(500);
                entity.HasOne(o => o.Consultation)
                      .WithOne(c => c.Ordonnance)
                      .HasForeignKey<Ordonnance>(o => o.NumCons)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Certificat>(entity =>
            {
                entity.HasKey(c => c.NumCart);
                entity.Property(c => c.ComCart).HasMaxLength(500);
                entity.HasOne(c => c.Patient)
                      .WithOne(p => p.Certificat)
                      .HasForeignKey<Certificat>(c => c.NumPat)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<APCI>(entity =>
            {
                entity.HasKey(a => a.NumApci);
                entity.Property(a => a.NomDoct).IsRequired().HasMaxLength(100);
                entity.Property(a => a.SpcDoct).HasMaxLength(100);
                entity.Property(a => a.DescpApci).HasMaxLength(300);
            });
        }
    }
}