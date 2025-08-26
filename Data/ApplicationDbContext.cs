using StudentManagementAsp.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementAsp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSet cho Students
    public DbSet<Student> Students { get; set; }
    
    // DbSet cho Products và Categories
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình relationship giữa Product và Category
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed data cho Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Điện tử" },
            new Category { CategoryId = 2, Name = "Sách" },
            new Category { CategoryId = 3, Name = "Quần áo" },
            new Category { CategoryId = 4, Name = "Thực phẩm" }
        );

        // Seed data cho Products
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                ProductId = 1, 
                Name = "Laptop Dell XPS 13", 
                Price = 25000000, 
                Description = "Laptop cao cấp với hiệu năng mạnh mẽ",
                CategoryId = 1 
            },
            new Product 
            { 
                ProductId = 2, 
                Name = "iPhone 15 Pro Max", 
                Price = 35000000, 
                Description = "Điện thoại thông minh cao cấp của Apple",
                CategoryId = 1 
            },
            new Product 
            { 
                ProductId = 3, 
                Name = "Lập trình C# từ cơ bản đến nâng cao", 
                Price = 250000, 
                Description = "Sách hướng dẫn lập trình C# chi tiết",
                CategoryId = 2 
            },
            new Product 
            { 
                ProductId = 4, 
                Name = "Áo thun nam", 
                Price = 150000, 
                Description = "Áo thun cotton 100% chất lượng cao",
                CategoryId = 3 
            }
        );

        // Seed data cho Students
        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                Id = 1,
                Name = "Nguyễn Văn An",
                Age = 20,
                Major = "Công nghệ thông tin",
                CreatedAt = DateTime.Now.AddDays(-30)
            },
            new Student
            {
                Id = 2,
                Name = "Trần Thị Bình",
                Age = 21,
                Major = "Khoa học máy tính",
                CreatedAt = DateTime.Now.AddDays(-15)
            },
            new Student
            {
                Id = 3,
                Name = "Lê Văn Cường",
                Age = 19,
                Major = "Hệ thống thông tin",
                CreatedAt = DateTime.Now.AddDays(-7)
            }
        );
    }
}
