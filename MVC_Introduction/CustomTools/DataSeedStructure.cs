using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Entities;
namespace MVC_Introduction.CustomTools
{
    public class DataSeedStructure
    {
        public static void AddCategories(ModelBuilder modelBuilder)
        {

            Category c = new()
            {
                ID = 1,
                CategoryName = "Kategori1",

            };


            modelBuilder.Entity<Category>().HasData(c);
        }
    }
}
