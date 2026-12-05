using LibraryManagement.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.DataAccess
{
    public class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            if (!await dbContext.Authors.AnyAsync())
            {
                dbContext.Authors.AddRange(
                    new Author { FirstName = "Leo", LastName = "Tolstoy", YearOfBirth = 1828 },
                    new Author { FirstName = "Jane", LastName = "Austen", YearOfBirth = 1775 },
                    new Author { FirstName = "Mark", LastName = "Twain", YearOfBirth = 1835 },
                    new Author { FirstName = "Virginia", LastName = "Woolf", YearOfBirth = 1882 },
                    new Author { FirstName = "Gabriel", LastName = "Garcia Marquez", YearOfBirth = 1927 });

                await dbContext.SaveChangesAsync();


                dbContext.Categories.AddRange(
                    new Category { Name = "Fiction" },
                    new Category { Name = "Non-Fiction" },
                    new Category { Name = "Science Fiction" },
                    new Category { Name = "Fantasy" },
                    new Category { Name = "Biography" });
                await dbContext.SaveChangesAsync();

            }
        }
    }
}
