using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Assignment11._3_WebAPI.Models;

namespace Assignment11._3_WebAPI.Data
{
    public class PetContext : DbContext
    {
        public DbSet<Pet> PetList { get; set; }

        public PetContext(DbContextOptions<PetContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pet>().HasData(
                new Pet { PetId = 1, PetType = "Dog", PetBreed = "Chihuahua Poodle Mix", PetName = "Mocha", PetBirthDate = new DateOnly(2012,05,05), PetGender = "Female", PetColor = "Black"},
                new Pet { PetId = 2, PetType = "Dog", PetBreed = "Toy Poodle", PetName = "Cookie", PetBirthDate = new DateOnly(2012, 10, 04), PetGender = "Male", PetColor = "White" },
                new Pet { PetId = 3, PetType = "Dog", PetBreed = "Toy Poodle", PetName = "Coco", PetBirthDate = new DateOnly(2013, 09, 12), PetGender = "Female", PetColor = "Apricot" },
                new Pet { PetId = 4, PetType = "Dog", PetBreed = "Toy Poodle", PetName = "Chibi", PetBirthDate = new DateOnly(2014, 07, 25), PetGender = "Male", PetColor = "Red" }
                );
        }

    }
}
