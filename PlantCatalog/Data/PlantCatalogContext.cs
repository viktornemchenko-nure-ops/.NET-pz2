using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using PlantCatalog.Models;

namespace PlantCatalog.Data;

public class PlantCatalogContext : DbContext
{
    private static string DbPath => Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, 
        "PlantCatalog.db"
    );

    public DbSet<Plant> Plants { get; set; } = null!;
    
    public DbSet<PlantCategory> Categories { get; set; } = null!;
    
    public DbSet<CareLevel> CareLevels { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PlantCategory>(entity =>
        {
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.HasMany(c => c.Plants)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CareLevel>(entity =>
        {
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(c => c.Description)
                .HasMaxLength(500);
            
            entity.Property(c => c.DifficultyRating)
                .IsRequired();

            entity.HasMany(c => c.Plants)
                .WithOne(p => p.CareLevel)
                .HasForeignKey(p => p.CareLevelId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(p => p.Id);
            
            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);
            
            entity.Property(p => p.ScientificName)
                .HasMaxLength(200);
            
            entity.Property(p => p.Description)
                .HasMaxLength(1000);
            
            entity.Property(p => p.Price)
                .HasPrecision(10, 2);
            
            entity.Property(p => p.IsAvailable)
                .HasDefaultValue(true);
            
            entity.Property(p => p.DateAdded)
                .HasDefaultValueSql("datetime('now')");

            entity.HasIndex(p => p.Name);
            entity.HasIndex(p => p.CategoryId);
            entity.HasIndex(p => p.CareLevelId);
            entity.HasIndex(p => p.IsAvailable);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlantCategory>().HasData(
            new PlantCategory { Id = 1, Name = "Кімнатні рослини", Description = "Рослини для вирощування в приміщенні" },
            new PlantCategory { Id = 2, Name = "Садові рослини", Description = "Рослини для відкритого ґрунту" },
            new PlantCategory { Id = 3, Name = "Овочеві культури", Description = "Рослини для вирощування овочів" },
            new PlantCategory { Id = 4, Name = "Плодові дерева", Description = "Дерева та кущі для вирощування фруктів" },
            new PlantCategory { Id = 5, Name = "Декоративні кущі", Description = "Кущі для озеленення та декору" }
        );

        modelBuilder.Entity<CareLevel>().HasData(
            new CareLevel { Id = 1, Name = "Легкий", Description = "Мінімальний догляд, підходить для початківців", DifficultyRating = 1 },
            new CareLevel { Id = 2, Name = "Помірний", Description = "Регулярний полив та базовий догляд", DifficultyRating = 2 },
            new CareLevel { Id = 3, Name = "Середній", Description = "Потребує уваги та періодичного догляду", DifficultyRating = 3 },
            new CareLevel { Id = 4, Name = "Складний", Description = "Вимагає досвіду та ретельного догляду", DifficultyRating = 4 },
            new CareLevel { Id = 5, Name = "Експертний", Description = "Для досвідчених садівників", DifficultyRating = 5 }
        );

        modelBuilder.Entity<Plant>().HasData(
            new Plant { Id = 1, Name = "Фікус Бенджаміна", ScientificName = "Ficus benjamina", Description = "Популярна кімнатна рослина з глянцевим листям", Price = 350.00m, IsAvailable = true, CategoryId = 1, CareLevelId = 2, DateAdded = DateTime.Now },
            new Plant { Id = 2, Name = "Монстера", ScientificName = "Monstera deliciosa", Description = "Тропічна рослина з великим різьбленим листям", Price = 450.00m, IsAvailable = true, CategoryId = 1, CareLevelId = 2, DateAdded = DateTime.Now },
            new Plant { Id = 3, Name = "Сансевієрія", ScientificName = "Sansevieria trifasciata", Description = "Невибаглива рослина, очищує повітря", Price = 200.00m, IsAvailable = true, CategoryId = 1, CareLevelId = 1, DateAdded = DateTime.Now },
            new Plant { Id = 4, Name = "Троянда чайна", ScientificName = "Rosa × odorata", Description = "Класична садова троянда з ароматними квітами", Price = 180.00m, IsAvailable = true, CategoryId = 2, CareLevelId = 3, DateAdded = DateTime.Now },
            new Plant { Id = 5, Name = "Лаванда", ScientificName = "Lavandula angustifolia", Description = "Ароматна рослина з фіолетовими квітами", Price = 120.00m, IsAvailable = true, CategoryId = 2, CareLevelId = 2, DateAdded = DateTime.Now },
            new Plant { Id = 6, Name = "Помідор Черрі", ScientificName = "Solanum lycopersicum var. cerasiforme", Description = "Компактний сорт для вирощування на балконі", Price = 45.00m, IsAvailable = true, CategoryId = 3, CareLevelId = 2, DateAdded = DateTime.Now },
            new Plant { Id = 7, Name = "Перець солодкий", ScientificName = "Capsicum annuum", Description = "Овочева культура для відкритого ґрунту", Price = 35.00m, IsAvailable = false, CategoryId = 3, CareLevelId = 3, DateAdded = DateTime.Now },
            new Plant { Id = 8, Name = "Яблуня Голден", ScientificName = "Malus domestica 'Golden Delicious'", Description = "Популярний сорт з солодкими плодами", Price = 850.00m, IsAvailable = true, CategoryId = 4, CareLevelId = 4, DateAdded = DateTime.Now },
            new Plant { Id = 9, Name = "Орхідея Фаленопсис", ScientificName = "Phalaenopsis", Description = "Екзотична квітуча рослина", Price = 550.00m, IsAvailable = true, CategoryId = 1, CareLevelId = 4, DateAdded = DateTime.Now },
            new Plant { Id = 10, Name = "Бузок", ScientificName = "Syringa vulgaris", Description = "Декоративний кущ з ароматними квітами", Price = 380.00m, IsAvailable = true, CategoryId = 5, CareLevelId = 2, DateAdded = DateTime.Now }
        );
    }

    public static void Initialize()
    {
        using var context = new PlantCatalogContext();
        context.Database.EnsureCreated();
    }
}
