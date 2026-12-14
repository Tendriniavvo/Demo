using Demo.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Plat> Plats => Set<Plat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("ingredient");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id)
                .HasColumnName("id");

            entity.Property(i => i.Nom)
                .HasColumnName("nom")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(i => i.Prix)
                .HasColumnName("prix")
                .IsRequired();

            entity.Property(i => i.Type)
                .HasColumnName("type")
                .HasMaxLength(50)
                .IsRequired();
        });


        modelBuilder.Entity<Plat>(entity => 
        {
            entity.ToTable("plat");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id)
                .HasColumnName("id");

            entity.Property(i => i.Nom)
                .HasColumnName("nom")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(i => i.Prix)
                .HasColumnName("prix")
                .IsRequired();

            entity.Property(i => i.Info)
                .HasColumnName("info")
                .HasMaxLength(255);
        });;
    }
}