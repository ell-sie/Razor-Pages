using Microsoft.EntityFrameworkCore;

namespace MyRazorApp.Models
{
    public class MyDBContext : DbContext
    {

        public DbSet<Person> People { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("MyDb");
        }
        
    }
}