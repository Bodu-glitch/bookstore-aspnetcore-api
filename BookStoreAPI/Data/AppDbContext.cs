using BookStoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Price).HasColumnType("decimal(18,2)");

            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
        });

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Lập trình", Description = "Sách về công nghệ và phần mềm" },
            new Category { Id = 2, Name = "Kinh tế", Description = "Sách kinh doanh và tài chính" },
            new Category { Id = 3, Name = "Kỹ năng mềm", Description = "Sách phát triển bản thân" }
        );

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Robert C. Martin", Bio = "Uncle Bob, tác giả Clean Code và Clean Architecture" },
            new Author { Id = 2, Name = "Martin Fowler", Bio = "Chuyên gia về kiến trúc phần mềm và refactoring" },
            new Author { Id = 3, Name = "Dale Carnegie", Bio = "Tác giả nổi tiếng về kỹ năng giao tiếp và lãnh đạo" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1, Title = "Clean Code", Price = 250000, Stock = 50,
                Description = "Hướng dẫn viết code sạch và dễ bảo trì",
                PublishedAt = new DateTime(2008, 8, 1), AuthorId = 1, CategoryId = 1
            },
            new Book
            {
                Id = 2, Title = "Refactoring", Price = 320000, Stock = 30,
                Description = "Kỹ thuật cải thiện thiết kế code hiện có",
                PublishedAt = new DateTime(2018, 11, 20), AuthorId = 2, CategoryId = 1
            },
            new Book
            {
                Id = 3, Title = "Đắc nhân tâm", Price = 89000, Stock = 100,
                Description = "Nghệ thuật thu phục nhân tâm của Dale Carnegie",
                PublishedAt = new DateTime(1936, 10, 1), AuthorId = 3, CategoryId = 3
            }
        );
    }
}
