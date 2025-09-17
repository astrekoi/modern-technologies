using Microsoft.EntityFrameworkCore;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Контекст базы данных для Entity Framework Core
  /// Демонстрация работы с базой данных (для будущих упражнений)
  /// </summary>
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Набор данных для персон в базе данных
    /// </summary>
    public DbSet<Person> Persons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      // Настройка модели для таблицы персон
      modelBuilder.Entity<Person>(entity =>
      {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
        entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Age).IsRequired(false);
        entity.Property(e => e.Phone).HasMaxLength(15);
        entity.Property(e => e.Email).HasMaxLength(100);
      });

      base.OnModelCreating(modelBuilder);
    }
  }
}
