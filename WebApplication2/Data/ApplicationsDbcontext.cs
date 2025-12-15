using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace WebApplication2.Data
{
    public class ApplicationsDbcontext:DbContext
    {
        public ApplicationsDbcontext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().ToTable("Product");
            modelBuilder.Entity<Category>().ToTable("category");
            modelBuilder.Entity<UserPermission>().ToTable("UserPermissions");
            modelBuilder.Entity<User>().ToTable("Users");
            //لو نفس اسم الtable
            // modelBuilder.Entity<Product>();


        }
        //public DbSet<User> Users { get; set; }
    }
}
