using Microsoft.EntityFrameworkCore;
using MyWebApi.Models.Entities;


namespace MyWebApi.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
