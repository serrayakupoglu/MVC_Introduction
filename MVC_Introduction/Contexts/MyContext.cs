using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Contexts
{
    public class MyContext:DbContext
    {
        public MyContext(DbContextOptions<MyContext> opt) : base(opt)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Category> Categories { get; set; }
    }
}
