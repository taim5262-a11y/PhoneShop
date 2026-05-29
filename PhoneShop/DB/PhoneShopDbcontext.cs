using Microsoft.EntityFrameworkCore;
using PhoneShop.Models;
using static NuGet.Packaging.PackagingConstants;

namespace PhoneShop.DB
{
    public class PhoneShopDbContext : DbContext
    {
        public PhoneShopDbContext(DbContextOptions<PhoneShopDbContext> options) : base(options)
        {
        }

        protected PhoneShopDbContext()
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrdersDetails> OrdersDetails { get; set; }

    }
}