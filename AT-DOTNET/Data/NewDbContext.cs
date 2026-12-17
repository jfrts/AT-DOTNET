using Microsoft.EntityFrameworkCore;

public class NewDbContext(DbContextOptions<NewDbContext> options) : DbContext(options)
{
    public DbSet<AT_DOTNET.Models.PacoteTuristico> PacoteTuristico { get; set; } = default!;
}
