using BookstoreApp.Data;

namespace BookstoreApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("ConnectionString");
            using AppDbContext dbContext = new(optionsBuilder.Options);

        }
    }
}
