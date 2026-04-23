using Microsoft.EntityFrameworkCore;

namespace EFCore01
{
    internal class BooksContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=ReadMoreBooksDb;User Id=sa;Password=[password];TrustServerCertificate=True;"
            );
        }
    }
}