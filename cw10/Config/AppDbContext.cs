using Microsoft.EntityFrameworkCore;
using cw10.Models;

namespace cw10.Config;

public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PC> PCs { get; set; }
        public DbSet<PCComponent> PCComponents { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<ComponentType> ComponentTypes { get; set; }
        public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PC>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Weight).IsRequired();
                entity.Property(e => e.Warranty).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.Stock).IsRequired();
            });

            modelBuilder.Entity<ComponentType>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Abbreviation).IsRequired().HasMaxLength(30);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<ComponentManufacturer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Abbreviation).IsRequired().HasMaxLength(30);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(300);
                entity.Property(e => e.FoundationDate).IsRequired().HasColumnType("date");
            });

            modelBuilder.Entity<Component>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).IsRequired().HasColumnType("char(10)");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Description).IsRequired(); // nvarchar(max)

                entity.HasOne(d => d.ComponentType)
                    .WithMany(p => p.Components)
                    .HasForeignKey(d => d.ComponentTypesId)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.ComponentManufacturer)
                    .WithMany(p => p.Components)
                    .HasForeignKey(d => d.ComponentManufacturersId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<PCComponent>(entity =>
            {
                entity.HasKey(e => new { e.PCId, e.ComponentCode });
                entity.Property(e => e.ComponentCode).HasColumnType("char(10)");
                entity.Property(e => e.Amount).IsRequired();

                entity.HasOne(d => d.PC)
                    .WithMany(p => p.PCComponents)
                    .HasForeignKey(d => d.PCId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Component)
                    .WithMany(p => p.PCComponents)
                    .HasForeignKey(d => d.ComponentCode)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
            );

            modelBuilder.Entity<ComponentManufacturer>().HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = DateTime.Parse("1969-05-01") },
                new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = DateTime.Parse("1993-04-05") },
                new ComponentManufacturer { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = DateTime.Parse("1994-01-01") }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "CPU0000001", Name = "Ryzen 7 7800X3D", Description = "8-core gaming processor", ComponentManufacturersId = 1, ComponentTypesId = 1 },
                new Component { Code = "GPU0000001", Name = "RTX 4080 Super", Description = "High-end gaming graphics card", ComponentManufacturersId = 2, ComponentTypesId = 2 },
                new Component { Code = "RAM0000001", Name = "Corsair Vengeance DDR5 16GB", Description = "DDR5 RAM module 16GB", ComponentManufacturersId = 3, ComponentTypesId = 3 }
            );

            modelBuilder.Entity<PC>().HasData(
                new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 },
                new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 },
                new PC { Id = 3, Name = "Budget Starter", Weight = 8.0, Warranty = 12, CreatedAt = DateTime.Parse("2026-05-01T10:00:00"), Stock = 3 }
            );

            modelBuilder.Entity<PCComponent>().HasData(
                new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 }
            );
        }
    }