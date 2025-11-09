using Microsoft.EntityFrameworkCore;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Domain.Entities.DailyNutrition> DailyNutrition { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<MealItem> MealItems { get; set; }

        // НЕТ UserProfiles!

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Calories).IsRequired();
                entity.Property(p => p.Protein).IsRequired();
                entity.Property(p => p.Fat).IsRequired();
                entity.Property(p => p.Carbs).IsRequired();
            });

            // Настройка DailyNutrition
            modelBuilder.Entity<Domain.Entities.DailyNutrition>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.HasMany(d => d.Meals)
                      .WithOne()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Настройка Meal
            modelBuilder.Entity<Meal>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.HasMany(m => m.Items)
                      .WithOne()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Настройка MealItem
            modelBuilder.Entity<MealItem>(entity =>
            {
                entity.HasKey(mi => mi.Id);
                entity.HasOne(mi => mi.Product)
                      .WithMany()
                      .HasForeignKey(mi => mi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // НЕТ настройки UserProfile
        }
    }
}