using LibraryManagement.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.DataAccess;

public class LibraryDbContext : IdentityDbContext<ApplicationUser>
{

    public LibraryDbContext(
        DbContextOptions<LibraryDbContext> options) : base(options)
    {
        
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Member>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Member>(member => member.UserId);

        builder.Entity<IdentityRole>()
            .HasData(
            new IdentityRole
            {
                Id = "67002d5d-791e-4db8-8c50-5066863fe3b7",
                Name = LibraryManagement.API.Entities.Roles.Member,
                NormalizedName = LibraryManagement.API.Entities.Roles.Member.ToUpper(),
                ConcurrencyStamp = "69481146-d760-45ad-bff2-6699873142a5"
            },
            new IdentityRole
            {
                Id = "3b1d724b-563e-44df-aea3-45755dce1e53",
                Name = LibraryManagement.API.Entities.Roles.Librarian,
                NormalizedName = LibraryManagement.API.Entities.Roles.Librarian.ToUpper(),
                ConcurrencyStamp = "6e9c25ff-9a39-471f-a887-9513714a0a07"
            });
    }
}
