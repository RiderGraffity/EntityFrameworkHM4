using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHM1
{
    internal class CategoryesContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ShopDatabase;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}