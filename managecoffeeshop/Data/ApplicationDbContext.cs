using managecoffeeshop.Models;
using managecoffeeshop.Models.EF;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUserModel>
    {
        
        public DbSet<Product> Products { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ThongKe> ThongKes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 

            modelBuilder.Entity<Customer>()
                .HasIndex(x => x.Phone)
                .IsUnique();
        }
    }
}
