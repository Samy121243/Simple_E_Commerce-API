using Api_Course2.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api_Course2.Data
{
    public class AppDnContext : IdentityDbContext<AppUser>
    {
        public AppDnContext(DbContextOptions<AppDnContext> op) :base(op) 
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Item> Items { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
