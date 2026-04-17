using Microsoft.EntityFrameworkCore;
using Kvalik26.Models;

namespace Kvalik26.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Qualification> Qualifications => Set<Qualification>();
    public DbSet<Master> Masters => Set<Master>();
    public DbSet<MasterService> MasterServices => Set<MasterService>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<QueueEntry> QueueEntries => Set<QueueEntry>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<QualificationRequest> QualificationRequests => Set<QualificationRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Role ---
        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Id).ValueGeneratedOnAdd();
        });

        // --- User ---
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Id).ValueGeneratedOnAdd();
            e.Property(u => u.Balance).HasDefaultValue(0m);
            e.HasOne(u => u.Role)
             .WithMany()
             .HasForeignKey(u => u.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Collection ---
        modelBuilder.Entity<Collection>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).ValueGeneratedOnAdd();
        });

        // --- Category ---
        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).ValueGeneratedOnAdd();
        });

        // --- Service ---
        modelBuilder.Entity<Service>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).ValueGeneratedOnAdd();
            e.Property(s => s.UpdatedAt).ValueGeneratedNever();
            e.HasOne(s => s.Collection)
             .WithMany()
             .HasForeignKey(s => s.CollectionId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Category)
             .WithMany()
             .HasForeignKey(s => s.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Qualification ---
        modelBuilder.Entity<Qualification>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.Id).ValueGeneratedOnAdd();
        });

        // --- Master ---
        modelBuilder.Entity<Master>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.HasOne(m => m.User)
             .WithMany()
             .HasForeignKey(m => m.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Qualification)
             .WithMany()
             .HasForeignKey(m => m.QualificationId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // --- MasterService ---
        modelBuilder.Entity<MasterService>(e =>
        {
            e.HasKey(ms => ms.Id);
            e.Property(ms => ms.Id).ValueGeneratedOnAdd();
            e.HasIndex(ms => new { ms.MasterId, ms.ServiceId }).IsUnique();
            e.HasOne(ms => ms.Master)
             .WithMany()
             .HasForeignKey(ms => ms.MasterId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ms => ms.Service)
             .WithMany()
             .HasForeignKey(ms => ms.ServiceId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // --- Booking ---
        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Id).ValueGeneratedOnAdd();
            e.HasOne(b => b.User)
             .WithMany()
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(b => b.Master)
             .WithMany()
             .HasForeignKey(b => b.MasterId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Service)
             .WithMany()
             .HasForeignKey(b => b.ServiceId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // --- QueueEntry ---
        modelBuilder.Entity<QueueEntry>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.Id).ValueGeneratedOnAdd();
            e.HasOne(q => q.Booking)
             .WithMany()
             .HasForeignKey(q => q.BookingId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // --- Review ---
        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Id).ValueGeneratedOnAdd();
            e.HasOne<User>()
             .WithMany()
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Service>()
             .WithMany()
             .HasForeignKey(r => r.ServiceId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasOne<Master>()
             .WithMany()
             .HasForeignKey(r => r.MasterId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // --- QualificationRequest ---
        modelBuilder.Entity<QualificationRequest>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.Id).ValueGeneratedOnAdd();
            e.Property(q => q.Status).HasDefaultValue("pending");
            e.HasOne(q => q.Master)
             .WithMany()
             .HasForeignKey(q => q.MasterId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ===================== SEED DATA =====================

        // Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "user" },
            new Role { Id = 2, Name = "master" },
            new Role { Id = 3, Name = "moderator" },
            new Role { Id = 4, Name = "admin" }
        );

        // Collections
        modelBuilder.Entity<Collection>().HasData(
            new Collection { Id = 1, Name = "Аниме" },
            new Collection { Id = 2, Name = "Новый год" },
            new Collection { Id = 3, Name = "Хэллоуин" },
            new Collection { Id = 4, Name = "Киберпанк" },
            new Collection { Id = 5, Name = "Нуар" }
        );

        // Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Кастомизация" },
            new Category { Id = 2, Name = "Создание косплея" },
            new Category { Id = 3, Name = "Праздничные услуги" }
        );

        // Qualifications
        modelBuilder.Entity<Qualification>().HasData(
            new Qualification { Id = 1, Title = "Стажёр lv1", Level = 1 },
            new Qualification { Id = 2, Title = "Мастер lv2", Level = 2 },
            new Qualification { Id = 3, Title = "Старший мастер lv3", Level = 3 },
            new Qualification { Id = 4, Title = "Эксперт lv4", Level = 4 },
            new Qualification { Id = 5, Title = "Гранд-мастер lv5", Level = 5 }
        );

        // Users (passwords pre-hashed with BCrypt for "password123")
        const string passwordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.";
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, RoleId = 4, FirstName = "Админ", LastName = "Системный", Login = "admin", PasswordHash = passwordHash, Balance = 0, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, RoleId = 3, FirstName = "Модератор", LastName = "Первый", Login = "moderator1", PasswordHash = passwordHash, Balance = 0, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 3, RoleId = 2, FirstName = "Иван", LastName = "Петров", Login = "master1", PasswordHash = passwordHash, Balance = 0, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 4, RoleId = 2, FirstName = "Мария", LastName = "Сидорова", Login = "master2", PasswordHash = passwordHash, Balance = 0, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 5, RoleId = 2, FirstName = "Алексей", LastName = "Козлов", Login = "master3", PasswordHash = passwordHash, Balance = 0, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 6, RoleId = 1, FirstName = "Анна", LastName = "Иванова", Login = "user1", PasswordHash = passwordHash, Balance = 5000, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 7, RoleId = 1, FirstName = "Дмитрий", LastName = "Смирнов", Login = "user2", PasswordHash = passwordHash, Balance = 3000, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 8, RoleId = 1, FirstName = "Елена", LastName = "Новикова", Login = "user3", PasswordHash = passwordHash, Balance = 7500, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 9, RoleId = 1, FirstName = "Сергей", LastName = "Морозов", Login = "user4", PasswordHash = passwordHash, Balance = 1500, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 10, RoleId = 1, FirstName = "Ольга", LastName = "Волкова", Login = "user5", PasswordHash = passwordHash, Balance = 10000, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Masters
        modelBuilder.Entity<Master>().HasData(
            new Master { Id = 1, UserId = 3, QualificationId = 2 },
            new Master { Id = 2, UserId = 4, QualificationId = 3 },
            new Master { Id = 3, UserId = 5, QualificationId = 1 }
        );

        // Services
        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, CollectionId = 1, CategoryId = 2, Name = "Косплей Наруто", Description = "Создание костюма Наруто", Price = 3500, UpdatedAt = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 2, CollectionId = 1, CategoryId = 1, Name = "Кастом меч аниме", Description = "Кастомизация меча в аниме-стиле", Price = 2000, UpdatedAt = new DateTime(2024, 2, 1, 12, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 3, CollectionId = 2, CategoryId = 3, Name = "Новогодний Дед Мороз", Description = "Костюм Деда Мороза", Price = 4000, UpdatedAt = new DateTime(2024, 3, 10, 9, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 4, CollectionId = 2, CategoryId = 3, Name = "Снегурочка", Description = "Костюм Снегурочки", Price = 3800, UpdatedAt = new DateTime(2024, 3, 11, 9, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 5, CollectionId = 3, CategoryId = 3, Name = "Хэллоуин ведьма", Description = "Костюм ведьмы на Хэллоуин", Price = 2500, UpdatedAt = new DateTime(2024, 4, 5, 14, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 6, CollectionId = 3, CategoryId = 1, Name = "Кастом тыква", Description = "Декоративная тыква на Хэллоуин", Price = 1200, UpdatedAt = new DateTime(2024, 4, 6, 11, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 7, CollectionId = 4, CategoryId = 2, Name = "Киберпанк V", Description = "Костюм персонажа V из Cyberpunk 2077", Price = 6000, UpdatedAt = new DateTime(2024, 5, 1, 10, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 8, CollectionId = 4, CategoryId = 1, Name = "Кастом кибер-протез", Description = "Декоративный кибер-протез", Price = 4500, UpdatedAt = new DateTime(2024, 5, 15, 16, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 9, CollectionId = 5, CategoryId = 2, Name = "Нуар детектив", Description = "Костюм детектива в стиле нуар", Price = 3200, UpdatedAt = new DateTime(2024, 6, 1, 10, 0, 0, DateTimeKind.Utc) },
            new Service { Id = 10, CollectionId = 5, CategoryId = 1, Name = "Кастом шляпа нуар", Description = "Кастомизация шляпы в стиле нуар", Price = 1800, UpdatedAt = new DateTime(2024, 6, 10, 12, 0, 0, DateTimeKind.Utc) }
        );

        // MasterServices
        modelBuilder.Entity<MasterService>().HasData(
            new MasterService { Id = 1, MasterId = 1, ServiceId = 1 },
            new MasterService { Id = 2, MasterId = 1, ServiceId = 2 },
            new MasterService { Id = 3, MasterId = 1, ServiceId = 7 },
            new MasterService { Id = 4, MasterId = 2, ServiceId = 3 },
            new MasterService { Id = 5, MasterId = 2, ServiceId = 4 },
            new MasterService { Id = 6, MasterId = 2, ServiceId = 9 },
            new MasterService { Id = 7, MasterId = 3, ServiceId = 5 },
            new MasterService { Id = 8, MasterId = 3, ServiceId = 6 },
            new MasterService { Id = 9, MasterId = 3, ServiceId = 10 },
            new MasterService { Id = 10, MasterId = 1, ServiceId = 8 }
        );

        // Bookings
        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, UserId = 6, MasterId = 1, ServiceId = 1, ScheduledAt = new DateTime(2024, 7, 10, 11, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2024, 7, 1, 10, 0, 0, DateTimeKind.Utc), Status = "active" },
            new Booking { Id = 2, UserId = 7, MasterId = 2, ServiceId = 3, ScheduledAt = new DateTime(2024, 7, 15, 14, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2024, 7, 2, 9, 0, 0, DateTimeKind.Utc), Status = "active" },
            new Booking { Id = 3, UserId = 8, MasterId = 3, ServiceId = 5, ScheduledAt = new DateTime(2024, 7, 20, 10, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2024, 7, 3, 11, 0, 0, DateTimeKind.Utc), Status = "completed" },
            new Booking { Id = 4, UserId = 9, MasterId = 1, ServiceId = 7, ScheduledAt = new DateTime(2024, 7, 25, 15, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2024, 7, 4, 12, 0, 0, DateTimeKind.Utc), Status = "active" },
            new Booking { Id = 5, UserId = 10, MasterId = 2, ServiceId = 9, ScheduledAt = new DateTime(2024, 8, 1, 10, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2024, 7, 5, 10, 0, 0, DateTimeKind.Utc), Status = "active" }
        );

        // QueueEntries
        modelBuilder.Entity<QueueEntry>().HasData(
            new QueueEntry { Id = 1, BookingId = 1, QueueNumber = 1 },
            new QueueEntry { Id = 2, BookingId = 2, QueueNumber = 2 },
            new QueueEntry { Id = 3, BookingId = 3, QueueNumber = 3 },
            new QueueEntry { Id = 4, BookingId = 4, QueueNumber = 4 },
            new QueueEntry { Id = 5, BookingId = 5, QueueNumber = 5 }
        );

        // Reviews
        modelBuilder.Entity<Review>().HasData(
            new Review { Id = 1, UserId = 8, ServiceId = 1, MasterId = null, Rating = 5, Comment = "Отличная работа!", CreatedAt = new DateTime(2024, 7, 21, 12, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 2, UserId = 6, ServiceId = null, MasterId = 1, Rating = 4, Comment = "Мастер очень профессиональный", CreatedAt = new DateTime(2024, 7, 11, 14, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 3, UserId = 7, ServiceId = 3, MasterId = null, Rating = 5, Comment = "Костюм получился шикарный", CreatedAt = new DateTime(2024, 7, 16, 10, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 4, UserId = 9, ServiceId = null, MasterId = 2, Rating = 3, Comment = "Неплохо, но можно лучше", CreatedAt = new DateTime(2024, 7, 26, 16, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 5, UserId = 10, ServiceId = 9, MasterId = null, Rating = 5, Comment = "Превосходный результат!", CreatedAt = new DateTime(2024, 8, 2, 11, 0, 0, DateTimeKind.Utc) }
        );

        // QualificationRequests
        modelBuilder.Entity<QualificationRequest>().HasData(
            new QualificationRequest { Id = 1, MasterId = 3, Status = "pending", CreatedAt = new DateTime(2024, 7, 1, 10, 0, 0, DateTimeKind.Utc) },
            new QualificationRequest { Id = 2, MasterId = 1, Status = "approved", CreatedAt = new DateTime(2024, 6, 1, 10, 0, 0, DateTimeKind.Utc) },
            new QualificationRequest { Id = 3, MasterId = 2, Status = "rejected", CreatedAt = new DateTime(2024, 5, 1, 10, 0, 0, DateTimeKind.Utc) }
        );
    }
}
