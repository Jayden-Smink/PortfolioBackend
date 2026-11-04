
using Microsoft.EntityFrameworkCore;

public class PortfolioDbContext : DbContext
{
    // Database-instellingen ontvangen
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
        : base(options)
    {
    }

    // Databasetabellen
    public DbSet<Project> Projects { get; set; }
    public DbSet<Blogpost> Blogposts { get; set; }
}
