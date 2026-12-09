using Microsoft.EntityFrameworkCore;
using MVVM_SPO.Model;

namespace MVVM_SPO.Data
{
    public class ApplicationContext: DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public ApplicationContext() 
        {
            if (Database.EnsureCreated())
            {

            }
            else
            {

            }
            Roles.Load();
            Users.Load();
            Products.Load();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=mvvmSPOdb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            Role user = new Role() { Id = 1, Name = "user" };
            Role maneger = new Role() { Id = 2, Name = "maneger" };
            Role admin = new Role() { Id = 3, Name = "admin" };

            modelBuilder.Entity<Role>().HasData(user, maneger, admin);
        }
    }
}
