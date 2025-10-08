using Microsoft.EntityFrameworkCore;
using Assignment21_Crudoperation.Models;

namespace Assignment21_Crudoperation.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Customer> Customers { get; set; }
    }
}
