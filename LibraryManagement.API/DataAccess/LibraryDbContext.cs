using LibraryManagement.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.DataAccess;

public class LibraryDbContext : DbContext
{

    public LibraryDbContext(
        DbContextOptions<LibraryDbContext> options) : base(options)
    {
        
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loans> Loans => Set<Loans>();

}
