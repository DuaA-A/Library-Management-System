using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer.Data;

public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var connectionString = "Host=localhost;Port=5432;Database=LibraryManagementDb;Username=postgres;Password=1234";

        var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseNpgsql(connectionString);

        return new LibraryDbContext(optionsBuilder.Options);
    }
}
