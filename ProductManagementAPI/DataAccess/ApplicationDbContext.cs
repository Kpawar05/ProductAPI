using Microsoft.EntityFrameworkCore;
using Model.Product;

namespace DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // This represents your table (or stored procedure result)
        public DbSet<Product> Products { get; set; }
    }
}
