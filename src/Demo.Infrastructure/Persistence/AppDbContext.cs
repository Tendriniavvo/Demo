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
    public DbSet<Recette> Recettes => Set<Recette>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();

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
        });

        modelBuilder.Entity<Recette>(entity => 
        {
            entity.ToTable("recette");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id)
                .HasColumnName("id");

            entity.Property(i => i.PlatId)
                .HasColumnName("plat_id")
                .IsRequired();

            entity.Property(i => i.IngredientId)
                .HasColumnName("recette_id")
                .IsRequired();

            entity.Property(i => i.Instruction)
                .HasColumnName("instruction")
                .HasMaxLength(255);

            entity.HasOne(i => i.plat)
                .WithMany()                
                .HasForeignKey(i => i.PlatId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.ingredient)
                .WithMany()
                .HasForeignKey(i => i.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);


        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id)
                .HasColumnName("id");
            entity.Property(u => u.Nom)
                .HasColumnName("nom")
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(u => u.Prenom)
                .HasColumnName("prenom")
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();
            entity.HasIndex(u => u.Email)
                .IsUnique();
            entity.Property(u => u.HashPassword)
                .HasColumnName("hash_password")
                .IsRequired();
            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasMaxLength(50)
                .IsRequired();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("product");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id)
                .HasColumnName("id");
            entity.Property(p => p.Nom)
                .HasColumnName("nom")
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(p => p.Description)
                .HasColumnName("description")
                .HasMaxLength(255);
            entity.Property(p => p.Prix)
                .HasColumnName("prix")
                .IsRequired();
        });
    }
}