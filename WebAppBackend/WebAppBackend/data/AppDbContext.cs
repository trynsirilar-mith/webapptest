using Microsoft.EntityFrameworkCore;
using WebAppBackend.models;

namespace WebAppBackend.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> Persons => Set<Person>();
        public DbSet<User> Users => Set<User>();

        public DbSet<Item> Items => Set<Item>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            for (int i = 1; i <= 10; i++)
            {
                modelBuilder.Entity<Item>().HasData(new Item
                {
                    Id = i,
                    Name = $"รายการที่ {i}",
                    Amount = i * 10000,
                    Status = "รออนุมัติ"
                });
            }

            modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, ProductCode = "ABCD-1234-EFGH-5678" },
            new Product { Id = 2, ProductCode = "1111-2222-3333-4444" },
            new Product { Id = 3, ProductCode = "CODE-BANK-TEST-0001" },
            new Product { Id = 4, ProductCode = "ITEM-0099-XYZW-8888" },
            new Product { Id = 5, ProductCode = "THAI-BEV0-9999-PROC" }
        );
        }

        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        public DbSet<QueueRecord> Queues => Set<QueueRecord>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductQR> ProductQRs => Set<ProductQR>();
        public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
        public DbSet<PostComment> PostComments => Set<PostComment>();
        public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    }
}
