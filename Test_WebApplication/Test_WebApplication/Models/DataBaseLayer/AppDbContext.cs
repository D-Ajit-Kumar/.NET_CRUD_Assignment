using Microsoft.EntityFrameworkCore;
using Test_WebApplication.Models.Entites;

namespace Test_WebApplication.Models.DataBaseLayer
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contact>().HasKey(Contact => Contact.Id);
            
        }
    }
}
